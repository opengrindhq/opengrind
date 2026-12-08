## Pattern

Compare the input with each of the few valid targets, and keep the cheapest. Here there are only two targets, and they are opposites.

## Key insight

The two alternating strings disagree at complementary positions. So one count tells you the cost of both: the count for one, and the length minus that count for the other.

## Questions that lead there

1. How many alternating strings of a given length are there?
2. Where do the two alternating strings differ from each other?
3. If a position is wrong for one pattern, what is it for the other?
4. Does a run of equal characters need one flip per neighbour pair?
5. How could one pass give you the cost of both patterns?

## Traps

- **Only one pattern.** Ask: "Could the string be closer to the pattern that starts with 1?" Let them run `single-one`.
- **Counting neighbour pairs.** Ask: "Can one flip break a whole run of equal neighbours?" Let them run `adjacent-count-trap`.

## Prerequisites

- Reading a string by position.
- Comparing a count with a total.
