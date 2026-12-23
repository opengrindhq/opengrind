Each row of `page_clicks` is one click on a website. `click_id` is different on every row. `member` is the name of the person who clicked, and the same name always means the same person. `clicked_at` is the moment of the click, as text in the form 'YYYY-MM-DD HH:MM:SS'. No column is ever NULL. The ids don't always follow time: a later click can have a lower `click_id`.

Count each person's sessions. Take that person's clicks in time order:

- The first click starts a session.
- A later click starts a new session if it comes more than 30 minutes after that person's click before it. If not, it stays in the same session.

A gap of exactly 30 minutes does not start a new session. Neither do two clicks at the same time. A session can run across midnight.

## Output

Two columns: `member`, and `sessions`, the number of that person's sessions. One row for each person in the table, in any order. If the table is empty, the result is empty.
