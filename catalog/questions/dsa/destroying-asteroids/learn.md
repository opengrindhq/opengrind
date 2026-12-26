## Pattern

A greedy walk over a sorted list: always take the smallest asteroid left.

## Key insight

The planet never shrinks, so taking an asteroid that fits can't hurt. If the smallest one left doesn't fit, nothing left does. Everything smaller is already absorbed, so no other order could have made the planet bigger by then.

## Questions that lead there

1. Show `question`. Which asteroids can this planet beat right now, and what does it weigh after each?
2. Take example 4, with a planet of 6 and the list 14, 3, 6, 30, 1. What happens if it meets them in the order given?
3. Once the planet can beat an asteroid, can that ever stop being true?
4. So can it hurt to take one that fits? Show `largest-fit`, then step through it.
5. How many looks did the grid count? How many could it be for 100,000 asteroids?
6. If any asteroid that fits is safe, which one is the easiest to find? What would you do to the list first?
7. Show `walk`, then step through it. How many looks now?
8. What if the smallest one left is too heavy? Show `stuck`, then step through it.
9. At the last step, could a different order have made the planet heavier than 13 before it met the 14 or the 30?

## Traps

- **Going in the given order.** Ask whether the list order decides anything. Let them run `input-order-trap`.
- **Ignoring the gains.** Ask what the planet weighs after it destroys the first asteroid. Let them run `gains-trap`.
- **Comparing the total.** Ask what the planet weighs at the moment it meets the 100. Let them run `total-trap`.
- **Asking for a strictly heavier planet.** Ask what happens when the two masses are the same. Let them run `example-3`.
- **Keeping the mass in 32 bits.** In C++ or Java, ask how heavy the planet can get. Let them run `large-all-max`.

## Prerequisites

- Sorting a list of numbers, and what it costs.
- Keeping a running total in a single pass.
- Saying why a greedy choice is safe, at least informally.
