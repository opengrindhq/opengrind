A video service records playback sessions and the ads shown during them. Each row of `playback_sessions` is one viewing session: the `viewer_id` who watched, and the times `started_at` and `ended_at`, as text in the form 'YYYY-MM-DD HH:MM:SS'. Each row of `ad_impressions` is one ad shown to a viewer: the `viewer_id` who saw it, and the time `shown_at`, in the same text form. A viewer can have many sessions and many ads, and two ads can share the same time. No column is ever NULL. All times have the same form, so an earlier time sorts before a later one.

An ad counts against a session when it was shown to the same viewer and its `shown_at` falls within the session. The moments exactly equal to `started_at` or `ended_at` count as inside. An ad shown to a different viewer never counts against a session. An ad shown before the start or after the end never counts either.

Return the `session_id` of every session that had no ad shown to its own viewer during it. A viewer who has no ad rows at all still gets all of their sessions back.

## Output

One column, `session_id`, with one row for each qualifying session. Each session appears once. The rows can come in any order.
