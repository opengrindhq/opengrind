## Pattern

Bitmask dynamic programming: one least total for each set of partners used.

## Key insight

Orders that used the same numbers of `nums2` leave the same numbers unused, for the same next number of `nums1`. So only the least total for each set matters.

## Questions that lead there

1. Show `question`. What is 3 XOR 6, bit by bit? Which partner would add the least for 8?
2. Would it always work to give each number its closest unused partner? Show `closest-first`, then step through it. What did the first choice cost the second number?
3. How could you be sure of the least total, with no cleverness at all? Show `every-order`, then step through it.
4. How many orders are there for 14 numbers?
5. Look at the two orange boxes in the last step. Which numbers has each path used, and what is left to pair?
6. So which of those two totals is worth keeping?
7. What would you store, then, and for which sets?
8. How do you know which number of `nums1` is next, from the set alone?
9. How can one integer say which numbers are used?
10. In what order can you go through those integers, so that a total is final before you go on from it? Show `every-set`, then step through it.
11. Where is the answer at the end?

## Traps

- **Taking the closest unused partner each time.** Ask: "What does this choice leave for the next number?" Let them run `greedy-trap`.
- **Sorting both arrays and pairing them in order.** Ask: "Are 1 and 2 close in XOR, just because they are neighbours?" Let them run `greedy-trap`.
- **Pairing the two closest numbers of all first.** Ask: "Can a cheap pair force an expensive one later?" Let them run `example-2`, where it gives 19.
- **Letting two numbers share a partner.** Ask: "Has that number of nums2 been used already?" Let them run `greedy-trap`, where sharing gives 1.
- **Tracking values instead of positions.** Ask: "If two numbers of nums2 are equal, how many times can you use that value?" Let them run `repeated-values`.
- **Starting every box at 0.** Ask: "What should a box say before any total reaches it?" Let them run `greedy-trap`, where this gives 0.

## Prerequisites

- XOR: a bit of the result is 1 where the two bits differ.
- Setting, testing and counting the bits of an integer.
- Filling a table from smaller cases to larger ones.
