## Pattern

Simulation replaced by number theory: work out what each door's toggles add up to, then write the answer directly.

## Key insight

A door is toggled once for each of its divisors. Divisors come in pairs that multiply to the door's number, and a pair cancels out. One toggle is left over only when a divisor is its own partner, and that happens exactly at the perfect squares.

## Questions that lead there

1. Show `question`. Which people toggle door 6? What do their numbers have in common?
2. How would you find the answer by doing just what the story says? Show `every-person`, then step through it.
3. After person 4 has gone, can door 4 change again? Why not?
4. At the last step, read down the column of door 10. How many toggles does it have, and how does it end?
5. Now read the column of door 9. What is different?
6. Person 2 toggles door 10. Which other person must toggle it too, and why?
7. Show `mirror-pairs`, and stay at its start. What does a cell have in common with its mirror? Which cells have none?
8. Step through it. Which doors are left open, and what kind of number are they?
9. When should the loop over the squares stop? What if the last door is itself a square? Show `one-short`, then step through it.

## Traps

- **Stopping before the last door.** Ask what happens to door 16 when there are 16 doors. Let them run `square-end-trap`.
- **Writing the square at its own number.** Doors count from 1 and positions from 0, so every open door lands one place too far. Let them run `three-doors`.
- **Starting a person's walk at the wrong door.** Person 3 begins at door 3, not at the door after it. Let them run `two-doors`.

## Prerequisites

- Loops that step by more than one.
- Multiples, divisors, and odd and even counts.
