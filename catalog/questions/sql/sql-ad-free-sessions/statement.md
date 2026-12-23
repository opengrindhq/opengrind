A video service records what its viewers watch and which ads they are shown.

Each row of `playback_sessions` is one viewing session, with a unique `session_id`: the viewer `viewer_id` watched from `started_at` to `ended_at`. A session never ends before it starts.

Each row of `ad_impressions` is one ad, with a unique `impression_id`: it was shown to the viewer `viewer_id` at `shown_at`.

A viewer can have many sessions. A viewer can also have many ads, some at the same time, or none. All times are text in the form `YYYY-MM-DD HH:MM:SS`, so an earlier time sorts before a later one. No column is ever NULL.

An ad counts against a session when it was shown to the same viewer, at or after `started_at` and at or before `ended_at`.

Return every session that no ad counts against. That includes every session of a viewer who was shown no ads.

## Output

One column, `session_id`, with one row for each of these sessions. The rows can come in any order.
