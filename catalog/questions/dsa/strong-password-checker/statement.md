A password is strong when all of these hold:

- It has at least 6 and at most 20 characters.
- It has at least one lowercase letter, one uppercase letter and one digit.
- No character appears three times in a row.

The password below breaks two of these rules.

<figure data-figure="question"></figure>

One edit inserts a character anywhere, deletes a character, or replaces a character with a different one.

Given `password`, return the fewest edits that make it strong. If it is already strong, return 0.

## Constraints

- `1 <= password.length <= 50`
- `password` has only English letters, digits, `.` and `!`.
