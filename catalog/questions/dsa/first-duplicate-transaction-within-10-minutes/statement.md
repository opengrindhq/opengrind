You get a list of transactions in the order they happened. Transaction `i` has ID `ids[i]` and happened at time `times[i]`, in minutes.

Times never go down: `times[i] <= times[i + 1]` for every `i`.

Scan the transactions in order. A transaction is a repeat if an earlier transaction had the same ID and happened at most 10 minutes before it. Only the most recent earlier transaction with that ID counts.

Return the ID of the first transaction that is a repeat, as a string. If no transaction is a repeat, return `NONE`.

## Constraints

- `2 <= ids.length == times.length <= 10^5`
- `0 <= ids[i] <= 10^9`
- `0 <= times[i] <= 10^9`
