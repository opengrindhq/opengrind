For each request, decide whether the user may make it. Requests arrive in order as two parallel lists: `user_ids[i]` is the user who made request `i`, and `times[i]` is when it arrived. Times never go backward.

A request is allowed (True) when the user has made at most `limit` requests in the `window` seconds that end at its time. To check, count this user's requests, including this one, whose time `t` is greater than `now - window` and at most `now`, where `now` is this request's time. If the count is at most `limit`, the answer is True.

If a request is refused (False), that user is refused from then on: every later request from the same user is False, even when the old requests have left the window.

Return one answer per request, in the same order as the requests.

## Constraints

- `1 <= len(user_ids) == len(times) <= 10^5`
- `0 <= user_ids[i] <= 10^9`
- `0 <= times[i] <= 10^9`, and `times` never decreases
- `1 <= limit <= 10^5`
- `1 <= window <= 10^9`
