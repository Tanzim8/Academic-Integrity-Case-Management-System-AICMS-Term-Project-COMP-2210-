import sqlite3
import bcrypt
from getpass import getpass

admin_id = "A001"
username = input("Enter admin username: ").strip()
password = getpass("Enter admin password: ")

if not username or not password:
    raise SystemExit("Username and password are required.")

password_hash = bcrypt.hashpw(
    password.encode("utf-8"),
    bcrypt.gensalt()
).decode("utf-8")

connection = sqlite3.connect("data/cases.db")

try:
    cursor = connection.cursor()

    cursor.execute("""
        INSERT INTO users (
            user_id, name, email, department,
            user_type, username, password_hash
        )
        VALUES (?, ?, ?, ?, ?, ?, ?)
    """, (
        admin_id,
        "System Administrator",
        "admin@example.com",
        "Administration",
        "Admin",
        username,
        password_hash
    ))

    connection.commit()
    print("Admin account created successfully.")

except sqlite3.IntegrityError:
    print("Admin ID or username already exists.")

finally:
    connection.close()