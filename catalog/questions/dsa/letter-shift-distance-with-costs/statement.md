Two strings `s` and `t` have the same length. Alongside them come two cost tables, `next_cost` and `previous_cost`, each with 26 numbers. Entry `j` is for the letter with index `j`, so `a` has index 0 and `z` has index 25.

In one operation you pick any position of `s` and shift its letter one step in one of two ways:

- Forward: `a` becomes `b`, `b` becomes `c`, and so on, with `z` wrapping around to `a`. This costs `next_cost[j]`, where `j` is the index of the letter before the shift.
- Backward: `b` becomes `a`, `c` becomes `b`, and so on, with `a` wrapping around to `z`. This costs `previous_cost[j]`, where `j` is the index of the letter before the shift.

Positions are independent. The shift distance from `s` to `t` is the least total cost of operations that turn `s` into `t`.

Return the shift distance.

## Constraints

- `1 <= s.length == t.length <= 10^5`
- `s` and `t` contain only lowercase English letters.
- `next_cost.length == previous_cost.length == 26`
- `0 <= next_cost[i], previous_cost[i] <= 10^9`
