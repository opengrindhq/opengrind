A chess tournament opens a new round every quarter of an hour, counting from midnight. So rounds start at `00:00`, `00:15`, `00:30` and so on, up to `23:45`. Every round lasts 15 minutes.

You log in at `login_time` and log out at `logout_time`. Both are strings in the form `hh:mm`, on a 24-hour clock. If the logout time comes before the login time, you stayed logged in through midnight, so the session runs until midnight and then again from midnight until the logout time.

Return how many rounds you sat through from start to finish. A round counts only if you were logged in from the moment it started until the moment it ended.

## Constraints

- `login_time` and `logout_time` are strings in the form `hh:mm`, with `00 <= hh <= 23` and `00 <= mm <= 59`.
- `login_time` and `logout_time` are not equal.
