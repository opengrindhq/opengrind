Each row of `page_clicks` is one click on a website. `member` is the name of the person who clicked, and `clicked_at` is the moment of the click as text in the form 'YYYY-MM-DD HH:MM:SS'. Neither column is ever NULL. A person can have any number of clicks, including just one. Two clicks can have the same time.

Split each person's clicks into sessions. Sort that person's clicks by time, and take the first click as the start of session 1. Each later click starts a new session when it comes more than 30 minutes after the click just before it for the same person. A click exactly 30 minutes after the previous one stays in the same session. Clicks at the same time stay in the same session. Clicks of different people never share a session, and a session can run across midnight.

Return, for each person who has at least one click, the person's name and the number of sessions. A person with no clicks does not appear.

## Output

Two columns, `member` and `sessions`, with one row for each person who has a click. The rows can come in any order.
