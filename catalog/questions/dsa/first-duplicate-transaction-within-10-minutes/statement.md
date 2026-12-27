You get a list of transactions in the order they happened. Transaction `i` has ID `ids[i]` and happened at minute `times[i]`. Times never go down, but several transactions can share a minute.

A transaction is a repeat if an earlier one in the list has the same ID and happened at most 10 minutes before it. Exactly 10 minutes counts.

<figure data-figure="question"></figure>

Return the ID of the first transaction in the list that is a repeat, as a string. If there is none, return `NONE`.

## Constraints

- `2 <= ids.length == times.length <= 10^5`
- `0 <= ids[i] <= 10^9`
- `0 <= times[i] <= 10^9`
- `times[i] <= times[i + 1]`
