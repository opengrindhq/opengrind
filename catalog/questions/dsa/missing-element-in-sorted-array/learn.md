## Pattern

Binary search over a sorted list for the first position where a count that never drops reaches a target.

## Key insight

The number of missing numbers on the way from the first value to position `i` is `nums[i] - nums[0] - i`. That count never drops along the list. So one count at the middle rules out about half of the positions. If the search ends at `lo`, the answer is `nums[0] + k + (lo - 1)`.

## Questions that lead there

1. Show `question`. Which is the first missing number here, and the second? Is 1 missing?
2. How many numbers are missing between two neighbours, without listing them?
3. How would you use those gaps to find the kth one? Show `walk`, then `walk-inside`, and step through each.
4. Could you skip some of the gaps? Show `count-at` with its list only. How many numbers are missing on the way from 2 to 8?
5. Reveal the rest of `count-at`. How do you write that count for position `i`?
6. Can the count drop from one position to the next? Why not? Show `never-drops`.
7. You count at the middle and get fewer than `k`. Where is the answer, and what can you rule out?
8. And if you get `k` or more? Show `halve`, then step through it.
9. You know how many list values lie below the answer. How does that give the answer? Show `add-back`.
10. What if even the last position has a count below `k`? Show `past-last`, then step through it.

## Traps

- **Counting from 1.** Ask: "Do numbers below the first value count?" Let them run `starts-high`.
- **Starting hi on the last position.** Ask: "What if no position reaches k?" Let them run `past-the-last`.
- **Adding lo instead of lo − 1.** The first value is where we start, so it isn't passed. Ask: "Which list values do you pass on the way up?" Let them run `example-1`.

## Prerequisites

- Binary search on a sorted list, for the first position that meets a condition.
- Counting the whole numbers between two values.
