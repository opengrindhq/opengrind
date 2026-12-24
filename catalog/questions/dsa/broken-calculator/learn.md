## Pattern

Work backwards from the target with a greedy choice: undo one press at a time, always the undo that can't cost more.

## Key insight

Going forward, both keys look possible at every number. Going backward, an odd number has one way to undo. An even number above the start has two, but halving right away never costs more, because two adds before a halving equal one add after it.

## Questions that lead there

1. Show `question`. From 4, what would you press first to reach 9? Can you be sure?
2. How would you find the fewest presses with no cleverness at all? Show `spread`, then step through it.
3. How many numbers might that visit when the target is a billion?
4. Turn it round. The display shows 9. Which of the two keys could have been pressed last?
5. Now it shows 10. Which keys could have been pressed last this time?
6. Suppose you undo a subtract from 10. What must you do before you can halve? Show `halve-first`, one row at a time.
7. Why is a halving still to come whenever the target is above the start?
8. What is left to do once the target is no bigger than the start? Show `walk-back`, then step through it.
9. About how many steps does that take for a target of a billion?

## Traps

- **Moving an odd target down.** Ask: "Which press would take the display from 6 to 7?" Let them run `odd-target-needs-up`.
- **Forgetting the gap.** Ask: "The target is now below the start. Are you there yet?" Let them run `overshoot-below-start`.
- **Doubling past the target, then subtracting.** Ask: "Is a subtract worth more before a double or after it?" Let them run `example-1`.
- **Halving an odd number and rounding.** Ask: "Doubling 4 gives 8. So how did the display get to 9?" Let them run `two-to-thousand`.
- **Searching every value.** Ask: "How many numbers would you visit for a billion?" Let them run `start-one-to-max`.

## Prerequisites

- Odd and even numbers, division and remainder.
- Breadth-first search, to see why the forward search is correct but slow.
