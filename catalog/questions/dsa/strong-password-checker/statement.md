A password is strong when all of these hold:

- It is at least 6 and at most 20 characters long.
- The password must include a lowercase letter, an uppercase letter and a digit.
- No character appears three times in a row.

Given a password, return the fewest edits that turn it into a strong one. An edit inserts one character, deletes one character, or replaces one character with a different character. A password that is already strong needs no edits, so the answer is 0.

## Constraints

- `1 <= password.length <= 50`
- `password` has only letters, digits, `.` and `!`.
