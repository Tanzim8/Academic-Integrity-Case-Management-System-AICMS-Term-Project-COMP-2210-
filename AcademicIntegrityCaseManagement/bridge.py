import json
import sys
import sqlite3

from services.records import (login_user, register_user, search_student_cases, search_faculty_cases, create_ed_case, get_full_case, update_full_case, delete_ed_case, update_student_case, search_cases, admin_get_all_cases, admin_search_cases, admin_delete_case, admin_get_all_users)

def main():
	try: 
		request = json.loads(sys.stdin.read())
		if request.get("action") == "login":
			username = request.get("username","")
			password = request.get("password","")
			
			user = login_user(username, password)

			if user: 
				response = {
					"success":True,
					"user_id": user[0],
					"name": user[1],
					"role": user[4]
				}
			else: 
				response = {
					"success": False,
					"message": "Invalid username or password."
			
				}
		elif request.get("action") == "register":
			user_id = request.get("user_id", "")
			name = request.get("name", "")
			email = request.get("email", "")
			department = request.get("department", "")
			user_type = request.get("user_type", "")
			username = request.get("username", "")
			password = request.get("password", "")

			if not all(
				isinstance(value, str) and value.strip()
				for value in [
					user_id, name, email, department,
					user_type, username, password
				]
			):
				print(json.dumps({
					"success": False,
					"message": "All fields are required."
				}))
				return

			if user_type not in ["Student", "Faculty"]:
				print(json.dumps({
					"success": False,
					"message": "Invalid user type."
				}))
				return
			try:
				registered = register_user(
					user_id,
					name,
					email,
					department,
					user_type,
					username,
					password
				)

				if registered:
					response = {
						"success": True,
						"message": "Registration successful!"
					}
				else:
					response = {
						"success": False,
						"message": "Registration failed."
					}

			except sqlite3.IntegrityError:
				response = {
					"success": False,
					"message": "User ID or username already exists, or a database constraint was violated."
				}
		elif request.get("action") == "student_cases":
					student_id = request.get("student_id", "")
					records = search_student_cases(student_id)

					response = {
						"success": True,
						"cases": records
					}
		elif request.get("action") == "faculty_cases":
			faculty_id = request.get("faculty_id", "")
			records = search_faculty_cases(faculty_id)
			response = {
				"success": True,
				"cases": records
			}
		elif request.get("action") == "create_case":
			case_info = request.get("case_info", {})

			try:
				case_id = create_ed_case(case_info)

				response = {
					"success": True,
					"case_id": case_id,
					"message": "Case created successfully!"
				}

			except ValueError as ex:
				response = {
					"success": False,
					"message": str(ex)
				}

			except sqlite3.IntegrityError:
				response = {
					"success": False,
					"message": "Invalid case information."
				}
		elif request.get("action") == "get_case_details":
			case_id = request.get("case_id")
			user_id = request.get("user_id")
			case_details = get_full_case(case_id, user_id)
			if case_details:
				response = {
					"success": True,
					"case_details": case_details
				}
			else:
				response = {
					"success": False,
					"message": "Case not found."
				}
		elif request.get("action") == "update_case":
			case_id = request.get("case_id")
			faculty_id = request.get("faculty_id")
			case_info = request.get("case_info")

			updated = update_full_case(case_id, faculty_id, case_info)

			if updated: 
				response = {
					"success": True,
					"message": "Case updated successfully!"
					}
			else:
				response = {
					"success": False,
					"message": "Case not found"
				}

		elif request.get("action") == "delete_case":
			case_id = request.get("case_id")
			faculty_id = request.get("faculty_id")

			deleted = delete_ed_case(case_id, faculty_id)

			if deleted:
				response ={
					"success": True,
					"message": "Case deleted successfully!"
				}
			else:
				response = {
					"success": False,
					"message": "Case not found or unauthorized to delete."
				}

		elif request.get("action") == "update_student_case":
			case_id = request.get("case_id")
			student_id = request.get("student_id")
			case_info = request.get("case_info")
			updated = update_student_case(case_id, student_id, case_info)
			if updated:
				response = {
					"success": True,
					"message": "Case updated successfully!"
				}
			else:
				response = {
					"success": False,
					"message": "Case not found or unauthorized to update."
				}
		elif request.get("action") == "search_cases":
			faculty_id = request.get("faculty_id")
			field = request.get("field")
			value = request.get("value")
			cases = search_cases(faculty_id, field, value)
			response = {
				"success": True,
				"cases": cases
			}

		elif request.get("action") == "admin_cases":
			admin_id = request.get("admin_id")

			cases = admin_get_all_cases(admin_id)

			if cases is not None:
				response = {
					"success": True,
					"cases": cases
				}
			else:
				response = {
					"success": False,
					"message": "Access denied. Admin privileges required."
				}

		elif request.get("action") == "admin_search_cases":
			admin_id = request.get("admin_id")
			field = request.get("field")
			value = request.get("value")

			cases = admin_search_cases(admin_id, field, value)

			if cases is not None:
				response = {
					"success": True,
					"cases": cases
				}
			else:
				response = {
					"success": False,
					"message": "Access denied. Admin privileges required."
				}

		elif request.get("action") == "admin_delete_case":
			admin_id = request.get("admin_id")
			case_id = request.get("case_id")

			deleted = admin_delete_case(admin_id, case_id)

			if deleted:
				response = {
					"success": True,
					"message": "Case deleted successfully."
				}
			else:
				response = {
					"success": False,
					"message": "Access denied or case not found."
				}

		elif request.get("action") == "admin_get_users":
			admin_id = request.get("admin_id")

			users = admin_get_all_users(admin_id)

			if users is not None:
				response = {
					"success": True,
					"users": users
				}
			else:
				response = {
					"success": False,
					"message": "Access denied. Admin privileges required."
				}
		else:
			response = {
				"success": False,
				"message": "Unknown action."
			}

	except Exception as e: 
		print(str(e), file=sys.stderr)
		response = {
			"success":False,
			"message": "Unable to process request."
		}


	print(json.dumps(response))

if __name__ == "__main__":
	main()