## Pattern

Binary search for where a yes-or-no answer changes. "Does this sum equal its index?" is no before the 0 and yes from the 0 on, so keep the range that holds the change and check its middle.

## Key insight

With only 1s so far, a sum is one more than its index. From the 0 on, each sum equals its index. So one sum tells you whether the 0 is later, or at this position or earlier.

## Questions that lead there

1. Show `question`. If `C` held only 1s, what would the sum at index 4 be?
2. Show `one-short` up to the early sum. Position 2 holds 3. What does that say about the first three entries of `C`?
3. Position 5 holds 5. What is different, and where can the 0 be? Then show the later sum.
4. How would you find the 0 with one pass from the left? Show `in-order`, then step through it.
5. How many positions does each green sum rule out in that pass? How many could it have ruled out?
6. Which position should you look at so that either answer rules out about half? Show `halve`, then step through it.
7. When the middle sum equals its index, why does `hi` move onto the middle and not past it?
8. When `lo` and `hi` meet, do you need to check the position that is left? Show `never-checked`, then step through it.
9. How many checks does that take for 100,000 entries?

## Traps

- **Dropping a middle that matches.** Ask: "Could the position you just checked be the 0 itself?" Let them run `example-1`, then show `dropped-middle` and step through it.
- **Stopping at any match.** Ask: "Could an earlier sum equal its index too?" Let them run `zero-at-two-of-eight`.
- **Looking for two equal neighbours.** Ask what the sums look like when the 0 comes first. Let them run `fake-first`.

## Prerequisites

- Running sums: each entry adds up everything from the start to that position.
- Searching a sorted list by checking its middle.
