## Pattern

One pass over a list, comparing each value with the one after it.

## Key insight

Reading backwards turns every pair of neighbours round. So a climb in the list is a drop in the backward list, and the answer is true exactly when the list never climbs.

## Questions that lead there

1. Show `question`. Read the columns from right to left. What must never happen for the answer to be true?
2. How would you check it by doing just what the question says? Show `write-it-out`, then step through it.
3. What does that second list cost for 100,000 values?
4. Take two neighbours in `nums`, such as 5 and 4. Where are they in the backward list, and in which order?
5. So what does a drop in `nums` turn into? And a climb? And a level step?
6. Then what must `nums` never do? Show `no-climb`, then step through it.
7. How many climbs does it take to make the answer false? Show `one-climb`, then step through it.
8. What should happen for a list with one value?

## Traps

- **Comparing only the ends.** Ask: "The first value is above the last. What could the values between them do?" Let them run `ends-only-trap`.
- **Rejecting equal neighbours.** Ask what 4 next to 4 looks like when read backwards. Let them run `all-equal`.
- **Comparing the wrong way round.** Checking that the list itself climbs answers a different question. Let them run `rising`.

## Prerequisites

- Arrays, and a loop over positions that stops one before the end.
