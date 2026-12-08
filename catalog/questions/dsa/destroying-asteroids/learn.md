## Pattern

A greedy order. Pick the step that is safe to take now and that only makes later steps easier.

## Key insight

The planet only grows, so beating an asteroid never makes another one harder to beat. The smallest asteroid left is therefore always safe to take, and taking it can only help what comes next. Sorting the masses gives that order directly.

## Questions that lead there

1. Once the planet can beat an asteroid, can it stop being able to later?
2. If the planet must pick one asteroid to fight next, which one is safest?
3. What does taking that asteroid do to the planet's mass?
4. Would any other order ever let the planet beat more asteroids?
5. Is there a reason to fight a bigger asteroid before a smaller one?
6. What is the cost of sorting, and what does that buy you over checking every order?

## Traps

- **Going in the given order.** Ask whether the list order decides anything. Let them run `input-order-trap`.
- **Ignoring the gains.** Ask what the planet's mass is after it destroys the first asteroid. Let them run `gains-trap`.
- **Comparing the total.** Ask whether the planet can take the 100 after it eats the 1. Let them run `total-trap`.

## Prerequisites

- Sorting an array, and the cost of doing it.
- The idea of an exchange argument: why swapping two steps does not make things better.
