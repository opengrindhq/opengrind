## Pattern

Sort, then pair in order. The proof is an exchange: swap two values that are in the wrong order, and the total rises.

## Key insight

Expand the square. Only the sum of value times position depends on the order, and it is subtracted twice. So large values belong at small positions.

## Questions that lead there

1. Show `question`. What does each column add to the total in the order given?
2. How would you find the best order with no cleverness at all? Show `every-order`, then step through it.
3. How many orders do ten values have? Could that work for 10,000?
4. Expand `(value - position)^2`. Which parts add up to the same amount in every order?
5. One part is left. Do we want its sum large or small?
6. Two neighbours hold 4 and 9, in that order. What happens to that sum if they swap?
7. So by how much does the total rise? Show `swap-up`, then step through it.
8. When does the swapping stop? What do the values look like then?
9. Does the starting order matter? Then how can we get to the end in one go?
10. Show `largest-first`, then step through it. Why can't the value just placed do better at a later position?

## Traps

- **Sorting from smallest to largest.** Ask which value is then multiplied by the largest position. Let them run `ascending-trap`.
- **Taking the farthest value for each position in turn.** Ask what it leaves for the last position. Let them run `small-dupes`.
- **Adding the squares in 32 bits.** One gap of 100,000 squares to 10 billion. Let them run `all-max`.
- **Worrying about a negative gap.** Ask for the square of -1. No special case is needed.

## Prerequisites

- Sorting a list, and a single pass over it.
- Expanding the square of a difference.
