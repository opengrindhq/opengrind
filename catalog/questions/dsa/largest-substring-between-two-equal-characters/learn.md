## Pattern

One walk along the string, looking up where each letter first appeared.

## Key insight

All the gaps that end at one position share their right end, so the longest one starts at the letter's first copy. One stored position per letter is enough, and it never changes.

## Questions that lead there

1. Show `question`. Which letters repeat, and what sits strictly between the two copies of each?
2. Two equal letters are side by side. How long is their gap?
3. How would you find the longest gap with no cleverness at all?
4. Show `each-pair`, then step through it. How many pairs does one comparison settle? How many pairs are there for 300 letters?
5. Why does `best` start at -1 and not at 0?
6. Stand on the last `a` of `axaya`. It has two earlier copies. Which one gives the longer gap, and why?
7. So what do you need to remember about each letter as you walk?
8. Show `first-copy`, then step through it. At position 2 the `a` is back. Should the table change?
9. In the last column, one pair is measured. Why can the other three be crossed out?
10. Show `nearest-copy`, then step through it. Which stored position was lost, and which pair was never measured?
11. How many letters can the table hold at most? What does that say about the space?

## Traps

- **Counting the two equal letters.** Ask: "Are the two letters part of the gap, or only what sits between them?" Let them run `two-same`.
- **Measuring from the previous copy.** Ask: "Could an earlier copy give a longer gap than the nearest one?" Let them run `nearest-pair-trap`.
- **Returning 0 when no letter repeats.** Ask: "How would the caller tell an empty gap from no gap at all?" Let them run `example-3`.

## Prerequisites

- Positions in a string, and subtracting them.
- Reading a dictionary or map by key, and what a lookup costs.
