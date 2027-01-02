## Pattern

Prefix sums turn each wait into the largest value of a simple formula over fixed points. Keep only the points on the upper convex hull, then binary search it for each query.

## Key insight

Each wizard is one fixed point, and the two manas only decide which point wins. A point on or below the line between two others never wins alone, so a few points are enough for every pair of potions.

## Questions that lead there

1. Show `question`. Why can't potion 1 start before time 2? What would happen at wizard 0?
2. Take two neighbouring potions. When does this one leave wizard `i`, counted from its own start? When does the next one arrive there?
3. So how long must the next potion wait for wizard `i`? Show `one-gap`, then step through it.
4. Which of those waits does the next potion have to respect? Why is the largest one enough?
5. How do the waits give the final answer? What is still missing after adding them up?
6. How much work is that for 5,000 wizards and 5,000 potions?
7. Look at the formula for one wizard's wait. Which parts change with the potions, and which never do?
8. Draw each wizard as a point: skill before it across, skill with it up. Show `drop-points` at its start. Which way is good for a point?
9. A point sits below the straight line from a point on its left to one on its right. Can it ever give the largest wait alone? Step through `drop-points`.
10. The line that is left gets flatter to the right. What does that say about the wait as you walk along it? Show `search-line`, then step through it.

## Traps

- **Starting when the first wizard is free.** A later wizard may still be busy. Let them run `one-pair`: this gives 58, and the answer is 65.
- **Starting when the whole row is free.** The potions then never overlap, which wastes time. On `example-1` this gives 30, and the answer is 26.
- **Letting a potion wait between wizards.** That is a different question with a smaller answer. On `falling-skill` it gives 205, and the answer is 223.
- **Trusting the slowest wizard.** The largest skill doesn't always set the wait, because the manas matter too. On `example-4` this gives 59, and the answer is 63.
- **Skipping the last wizard.** The last one often decides the wait. Let them run `last-wizard-binds`: this gives 102, and the answer is 201.
- **Keeping the wrong edge of the points.** The bottom edge gives 49 on `example-4`, and the answer is 63.

## Prerequisites

- Prefix sums.
- Binary search for a peak in values that rise, then fall.
- Reading points and straight lines on a plane.
