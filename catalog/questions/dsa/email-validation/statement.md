You are given a string `email`. Decide whether it is shaped like an email address.

Return `Accepted` if all four rules hold, and `Rejected` if any of them fails:

- The string has exactly one `@`.
- The `@` is neither the first character nor the last.
- At least one `.` comes after the `@`.
- At least two characters come after the last `.`.

<figure data-figure="question"></figure>

Nothing else is checked. For example, `user@.org` is accepted. The string can be empty, and an empty string is rejected.

## Constraints

- `0 <= email.length <= 100000`
- `email` contains only printable ASCII characters.
