## Pattern

Play out the process, then find the amount every step changes by, and divide instead of looping.

## Key insight

Put one empty aside. Each trade uses it with `num_exchange - 1` empties from the rest, and the new bottle's empty takes its place. So the number of trades is `num_bottles - 1` divided by `num_exchange - 1`, rounded down.

## Questions that lead there

1. Show `question`. After you drink these six bottles, what do you hold, and what can it buy?
2. What happens to a bottle you got from a trade, once you drink it?
3. Show `play-trades` at its start, with 11 bottles at 3 empties a trade. How many trades can you make right away, and how many empties do you hold after drinking those bottles? Then step through it.
4. When do you have to stop?
5. In one trade, how many empties leave the pile, and how many come back?
6. Show `count-groups` at its start, with 20 bottles at 5 empties a trade. If one empty is put aside, how many are in the rest? Step to check.
7. The first trade uses the one aside. How many does it take from the rest, and what replaces the one aside?
8. So how many trades fit in the rest? Step to the end.
9. What does this give for a single bottle?

## Traps

- **Forgetting the empties from new bottles.** Ask: "Where do the bottles from a trade go after you drink them?" Let them run `chain-trades`.
- **Forgetting the one put aside.** Dividing all the starting bottles into groups counts a trade too many. Ask: "With four empties at three a trade, what do you hold after the first trade?" Let them run `exact-split-trap`.
- **Dividing by the full price.** Ask: "Does the pile really shrink by all the empties you hand over?" Let them run `chain-trades`.
- **Stopping one trade early.** Ask: "What can you do when you hold exactly enough empties for one trade?" Let them run `thirteen-thirteen`.

## Prerequisites

- Division with a remainder.
- Following a loop where two counts change together.
