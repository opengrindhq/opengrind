## Pattern

One pass that numbers the items inside each run of equal neighbours, with a count kept for each value.

## Key insight

Two dishes of one type clash only inside a run of that type. So each run can be settled alone: take every other dish, starting with its first.

## Questions that lead there

1. Show `question`. How many dishes of type 7 are there, and how many of them can you pick?
2. Think about one type only. Walking from the left, when can you pick a dish, and when must you leave it?
3. Why is it safe to pick the first dish you can?
4. How would you find the answer for every type? Show `per-type`, then step through it.
5. How many dishes does each walk read, and how many of them matter to it?
6. Can a dish of another type ever stop you from picking this one?
7. So where do all the clashes happen? What do you need to know about a dish to decide on it?
8. Show `one-pass`, then step through it. When does the place go back to 1?
9. In a run of five, why can't you pick more than three?
10. Two types tie. Which one wins, and does the order you compare them in matter? Show `choosing`, then step through it.

## Traps

- **Counting every dish of a type.** Ask: "Can you pick both of two dishes that touch?" Let them run `total-count-trap`.
- **Taking one dish from each run.** Ask how many fit in a run of five. Let them run `run-slip-trap`.
- **Halving a run and rounding down.** Ask what a run of one gives. Let them run `rising-runs`.
- **Giving a tie to the larger type.** Let them run `two-types-tie`.

## Prerequisites

- Arrays and a single pass over them.
- Hash maps for counting.
