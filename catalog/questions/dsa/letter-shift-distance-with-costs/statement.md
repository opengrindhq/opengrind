You are given two strings `s` and `t` of the same length, and two lists of 26 costs, `next_cost` and `previous_cost`.

In one operation you pick a position of `s` and shift its letter one step, in either direction:

- **Forward:** `a` becomes `b`, `b` becomes `c`, and so on. `z` becomes `a`. This costs `next_cost[j]`.
- **Backward:** `b` becomes `a`, `c` becomes `b`, and so on. `a` becomes `z`. This costs `previous_cost[j]`.

Here `j` is the index of the letter before the shift: 0 for `a`, 1 for `b`, up to 25 for `z`.

<figure data-figure="question"></figure>

You may shift the same position as many times as you like. Return the least total cost that turns `s` into `t`. It is 0 when the two strings are already equal.

## Constraints

- `1 <= s.length == t.length <= 10^5`
- `s` and `t` contain only lowercase English letters.
- `next_cost.length == previous_cost.length == 26`
- `0 <= next_cost[i], previous_cost[i] <= 10^9`
- The answer can be larger than a 32-bit integer holds.
