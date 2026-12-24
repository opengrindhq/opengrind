## Pattern

Fewest pieces that add up to a total. Work out every small total once, then let each bigger one look back at them.

## Key insight

The fewest squares for a total is one more than the fewest for what is left after taking one square away. Try every square that fits, because the biggest isn't always best. What is left is always smaller, so its answer can already be stored.

## Questions that lead there

1. Show `question`. What is the fewest squares for 5? For 12?
2. For 12, what happens if you take 9 first? Is there something better?
3. If no first square is sure to be right, what do you have to try?
4. After you take one square away, what question is left?
5. Show `tries` and step through it. At each step, what does the total left need, and what does this square add? Which total is worked out twice?
6. Does the answer for that total depend on how you got to it? What could you do with it the first time?
7. Which totals must be known before you can work out 12? So in what order would you fill them in?
8. Show `boxes` and step through it. Which boxes does each new box look back at? Why are they always final?
9. In the last step, which square leads to the smallest box? Why isn't it the biggest square?

## Traps

- **Taking the biggest square that fits.** Ask: "Could a smaller first square leave something easier?" Let them run `eighteen`.
- **Leaving n out of the squares.** Ask: "Can n itself be one of the squares?" Let them run `perfect-four`.

## Prerequisites

- Recursion, and why it can repeat work.
- Filling an array from left to right, with each entry built from earlier ones.
