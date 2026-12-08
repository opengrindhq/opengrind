## Pattern

Search over the answer. Test one candidate with a yes-or-no check that gets easier as the number grows, then throw away half the range.

## Key insight

If a capacity works, every bigger capacity works too. So test the middle capacity by counting the days greedy loading needs. If it fits, the answer is at or below that capacity. If it does not, the answer is above it. The lowest capacity that works is the answer.

## Questions that lead there

1. What is the smallest capacity that could possibly work? What capacity surely works?
2. Given one capacity, how many days do the packages need? How would you count them?
3. If a capacity works, does a bigger one work too? If one fails, does a smaller one fail?
4. After one test, which part of the range can you throw away?
5. How many tests does that take for a range of a few million?

## Traps

- **Accepting only capacities that beat the day limit.** A capacity that fits in exactly the allowed days is still an answer. Let them run `two-day-exact-fit`.
- **Starting the search at the average load.** Ask: "Can a package heavier than the average be split across days?" Let them run `heavy-package-in-middle`.

## Prerequisites

- Binary search over a range of integers, including its bounds.
- Greedy packing: fill a day until the next item does not fit.
