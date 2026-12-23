Each row of `call_log` is one phone call between two different users. `caller_id` is the user who dialled and `callee_id` is the user who was rung. `placed_at` is when the call started, as text in the form 'YYYY-MM-DD HH:MM:SS'. `call_id` is unique, but its order need not match the order of the calls. No column is NULL.

A call counts for both users, whoever dialled. For each of them, the other person is the user at the other end.

Take all of one user's calls on one calendar day, which is the date part of `placed_at`. The first call is the earliest and the last call is the latest. No user has two calls that start at the same second. The user qualifies on that day if the other person is the same on the first call and on the last. A day with only one call qualifies, because that call is both the first and the last.

Return every user who qualifies on at least one day. If nobody does, return no rows.

## Output

One column, `user_id`. Each user appears once, however many days they qualify on. The rows can come in any order.
