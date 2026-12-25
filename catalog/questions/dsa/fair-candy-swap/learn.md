## Pattern

Turn a condition on a pair into the one value each element needs, then look that value up in a set.

## Key insight

Whatever Alice loses in a trade, Bob gains. So the totals meet in the middle, and her box must be bigger than his by exactly half the gap (smaller, when Bob holds more). Once her box is chosen, only one size from Bob will do, and one lookup says whether he has it.

## Questions that lead there

1. Show `question`. How would you find a fair trade with no cleverness at all?
2. If Alice gives a 5 and gets a 4, what happens to her total? What happens to Bob's?
3. So how much closer do the two totals get? Show `every-trade`, then step through it.
4. How many trades is that for 10,000 boxes each?
5. Show `half-gap` at its start. How much of the gap must leave Alice's side? Then show its step.
6. Alice picks her 5. Which size must she get back? Could any other size work?
7. How could you tell whether Bob has that size, without scanning his boxes each time?
8. Show `partner`, then step through it. When a lookup finds nothing, which trades does it rule out?
9. What changes if Bob holds more than Alice?

## Traps

- **Using the whole gap instead of half.** Ask: "If Alice loses 6 and Bob gains 6, how far did the gap move?" Let them run `example-4`, where it finds a trade that isn't fair.
- **Using the wrong sign.** Ask: "Alice holds more. Should the box she gives be the bigger one or the smaller one?" Let them run `single-bob-box`.
- **Walking two sorted lists the wrong way.** Ask: "Her box isn't far enough above his. Whose list should move to a bigger box?" Let them run `single-bob-box`.

## Prerequisites

- Sets, and what checking for a value in one costs.
- Adding up a list in one pass.
- Solving a short equation for one unknown.
