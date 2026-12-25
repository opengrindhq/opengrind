## Pattern

Simulation, which means following a process step by step, with the biggest step that still gives the same result. Here that step is a whole gift, not a single candy.

## Key insight

Every candy of a gift goes to the same person, so a whole gift can be added at once. The gifts keep growing, so even a billion candies make only 44,721 of them.

## Questions that lead there

1. Show `question`. Who gets the fourth gift, and how big is it?
2. Show `one-candy`, then step through it. How many steps in a row go to the same person? What decides when that changes?
3. How many steps would this take for a billion candies?
4. What stays the same for every candy inside one gift? What could you do with that?
5. Show `by-gift`, then step through it. Before the last step, ask what person 0 gets.
6. Compare the last steps of `one-candy` and `by-gift`. Are the totals the same? How many steps did each take?
7. Show `few-gifts`, one part at a time. How many candies do four gifts use? How many would ten use?
8. After the last person, what goes back to the start, and what doesn't?
9. Show `restart`, then `overshoot`. What did each version get wrong?

## Traps

- **Starting each round at 1.** Ask how big the first gift of round 2 is. Let them run `fixed-gift-trap`, where this gives 3 and 6, not 4 and 5.
- **Giving the last gift in full.** Ask what the totals must add up to. Let them run `short-last-trap`, where this hands out 10 candies from a pile of 8.
- **Leaving out people who get nothing.** Ask how long the answer is when the pile is small. Let them run `example-3`.
- **Stepping past the last person.** Ask who comes after the last person. Let them run `example-2`.

## Prerequisites

- Loops and lists.
- The remainder, `%`, for going back to the front of a row.
