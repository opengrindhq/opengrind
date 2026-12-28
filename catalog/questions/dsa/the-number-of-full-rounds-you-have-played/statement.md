A chess tournament starts a new round every 15 minutes, counting from midnight. Rounds start at `00:00`, `00:15`, `00:30` and so on, up to `23:45`. Each one lasts 15 minutes, so it ends just as the next begins.

You log in at `login_time` and log out at `logout_time`, both on a 24-hour clock. If the logout time is earlier than the login time, you stayed logged in through midnight and logged out the next day.

Return how many full rounds you played. A round counts only if you were logged in from the moment it started until the moment it ended. Logging in exactly when a round starts, or logging out exactly when it ends, still counts.

<figure data-figure="question"></figure>

## Constraints

- `login_time` and `logout_time` are strings in the form `hh:mm`, with `00 <= hh <= 23` and `00 <= mm <= 59`.
- `login_time` and `logout_time` are not equal.
