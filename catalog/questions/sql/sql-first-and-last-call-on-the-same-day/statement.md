Every call in the `call_log` table joins two users. `caller_id` is the user who dialled and `callee_id` is the user who was rung. A call counts for both users, whichever one dialled. `placed_at` is the time the call started, as text in the form 'YYYY-MM-DD HH:MM:SS', read as local time with no time zone. `call_id` is unique. No column is ever NULL. No call has the same user as caller and callee. Two calls that involve the same user never start at the same second.

Take one user and one calendar day, meaning the date part of `placed_at`. Look at every call that user was part of on that day, whether they dialled it or were called. The first call is the one with the earliest `placed_at`, and the last call is the one with the latest. Each call has an other person: the user at the other end of it.

A user qualifies on that day if the other person on their first call is the same as the other person on their last call. A day with only one call qualifies too, because its first and last call are the same call.

Return the `user_id` of every user who qualifies on at least one day. Each user appears once, even if they qualify on several days. If the table is empty, or no user qualifies, the result has no rows.

## Output

One column, `user_id`, with one row for each user who qualifies on at least one day. The rows can come in any order.
