## Pattern

Count each bit position on its own, then build the result from the counts.

## Key insight

A bit of the answer depends only on how many numbers have a 1 there. It doesn't matter which numbers they are, or what the other bits hold. So one count for each column decides everything.

## Questions that lead there

1. Show `question`. How many of these numbers have a 1 in the last column? Is that enough for this `k`?
2. If at least `k` numbers share a place, what would the AND of `k` of them keep?
3. How could you use that with no cleverness at all? Show `every-group`, then step through it.
4. How often was the 4s place found? How many groups would 50 numbers make with `k` at 10?
5. Show `one-column`. Four numbers have a 1 in the 4s column. Does it matter which three you pick?
6. Now show the 1s column. Why can no group of three switch that place on?
7. So what is the one thing you need to know about a column? Show `count-columns`, then step through it.
8. The 8s column has exactly three ones. Is it on or off?
9. How many columns do you need for values below 2^31?

## Traps

- **Asking for more than k.** Ask: "If exactly k numbers have a 1 here, is the bit on?" Let them run `exactly-k`.
- **Asking for exactly k.** Ask what a count above k should do. Let them run `unsorted-mix`.
- **Stopping before bit 30.** Ask how many binary digits 2^31 - 1 has. Let them run `top-value-pair`.
- **One count for all the columns.** Ask when the count must go back to 0. Let them run `exactly-k`.

## Prerequisites

- Binary digits, and reading one of them with a shift and `& 1`.
- Switching one bit on with `|=`.
- What the AND of two numbers gives.
