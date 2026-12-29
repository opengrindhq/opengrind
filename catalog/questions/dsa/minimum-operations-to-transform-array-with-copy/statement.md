You get two lists of whole numbers. `a` has `n` entries and `b` has `n + 1`. Values may repeat, and neither list is in any special order.

One step does one of these:

- Add 1 to one entry of `a`, or subtract 1 from it.
- Copy any entry of `a`, with the value it has at that moment, and put the copy at the end of `a`.

<figure data-figure="question"></figure>

Return the fewest steps that make `a` match `b`. The two lists match when they hold the same values, each the same number of times, in any order.

## Constraints

- `1 <= n <= 10^5`
- `0 <= a[i] <= 10^9`
- `0 <= b[i] <= 10^9`
- `b` has length `n + 1`
