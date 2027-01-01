## Pattern

Fix the two middle positions, count the choices on each side, and multiply. Running counts keep both sides ready.

## Key insight

Once the second and third values are chosen, the first and last no longer depend on each other. The first only has to be below the third, and the last only has to be above the second.

## Questions that lead there

1. Show `question`. In words, how do the four values of a group compare?
2. How would you count the groups with no cleverness at all? Show `every-group`, then step through it.
3. How many groups of four are there for 4,000 positions?
4. Suppose the second and third values are already chosen. What must be true of them? Show `one-pair` at its first stage.
5. Which values can be first? Which of the two middle values limits them? Show the left box.
6. Which values can be last, and what limits them? Show the right box.
7. Does the choice of the first value change which last values are allowed? So how many groups does this pair make?
8. What happens when you do that for every middle pair? Show `every-middle`, then step through it.
9. With the third position fixed, how can one walk give the left count for every second position?
10. When the third position moves one place right, which of the "bigger after" counts change? Show `after-counts`, then step through it.

## Traps

- **Comparing the first value with the second.** It must be below the third, which is lower. Ask: "In the pair 5 and 2, can 3 come first?" Let them run `trap-left-slip`.
- **Comparing the last value with the third.** It must be above the second, the higher of the two. Let them run `example-1`.
- **Never updating the "bigger after" counts.** Values already passed are still counted as coming later. Let them run `example-3`, where the answer is 0.
- **A 32-bit total.** In C++ or Java the count overflows. Let them run `random-4000`.

## Prerequisites

- Nested loops over pairs of positions.
- Keeping a running count while walking along an array.
- Multiplying two independent choices.
