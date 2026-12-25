## Pattern

One pass over the integers with one value, where the number of steps done, `% 4`, gives the place in a repeating order.

## Key insight

The operation depends only on how many steps are done, not on the integer. When the loop reaches `i`, `n - i` steps are done, so the place is `(n - i) % 4`.

## Questions that lead there

1. Show `question`. Which operation does each of these integers get, and what is the value at the end?
2. Could you write out a list of all the operations first? How long is it for the largest `n`, and how many different ones does it hold?
3. Number the places in the order 0 to 3. Which place comes after 3?
4. When you reach the integer `i`, how many steps are already done?
5. So how do you get the place without any list? Show `two-rounds`, then step through it.
6. What happens if the steps done are used as the place with no `% 4`? Show `no-restart`, then step through it.
7. Could the integer itself give the place? Show `place-from-integer`, then step through it.
8. What happens when the integers run out in the middle of a round?
9. Is this faster than writing the list out? What does it save?

## Traps

- **Never going back to place 0.** Ask: "How many steps are done when you reach the last integer, and which place is that?" Let them run `n-5`.
- **Taking the place from the integer itself.** Ask: "Do the places go up or down when the integers go down?" Let them run `n-4`. The test with `n = 8` doesn't catch this one.
- **Going from 1 up.** Ask: "Which integer gets the first multiply?" Let them run `n-3`.
- **Keeping the fraction after a divide.** Ask: "What is 3 divided by 2, and what does the next step use?" Let them run `n-10`. The test `n-3` misses a version that rounds down only at the end.

## Prerequisites

- Division of integers, rounded down, and its remainder.
- A loop that counts down.
