A service limits how often each user may send requests. Request `i` is sent by user `user_ids[i]` at second `times[i]`. The requests are listed in the order they arrive, so times never go down, but several can be equal.

Decide each request in turn. Let `now` be its time. Count this request and the same user's earlier requests in the list whose time is greater than `now - window`. A request exactly `window` seconds old no longer counts.

- If the count is at most `limit` and the user has never been refused, the request is allowed.
- If the count is over `limit`, the request is refused, and so is every later request from that user, however long they wait.

<figure data-figure="question"></figure>

Each user is counted alone. Return a list with one answer per request, in the same order: `True` if it is allowed, `False` if it is refused.

## Constraints

- `1 <= len(user_ids) == len(times) <= 10^5`
- `0 <= user_ids[i] <= 10^9`
- `0 <= times[i] <= 10^9`, and `times` never decreases
- `1 <= limit <= 10^5`
- `1 <= window <= 10^9`
