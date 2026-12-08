Given a string, decide whether it is shaped like a well-formed email address under four structural rules.

The string passes only when every rule below holds:

- There is exactly one `@` in it.
- At least one `.` appears after that `@`.
- The `@` is neither the first nor the last character.
- Two or more characters follow the final `.`.

Answer with the label Accepted when the string passes every rule, and with the label Rejected when it does not.

## Constraints

- `0 <= email.length <= 100000`
- `email` contains only printable ASCII characters.