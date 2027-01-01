## Pattern

Counting with a recurrence: take one well-chosen item out, sort the cases by where it stood, and reuse the counts for fewer items.

## Key insight

The shortest stick never hides another. So it adds one to the number seen when it stands first, and changes nothing when it stands behind any of the others.

## Questions that lead there

1. Show `question`. Why is stick 3 hidden in the left lineup but seen in the right one?
2. How would you count with no cleverness at all? Show `every-lineup`, then step through it.
3. How many lineups is that for 12 sticks? For 1000?
4. Now pull one stick out of a lineup. Which stick could you take so that the others look exactly the same as before?
5. Show `slip-in` at its first stage. If stick 1 goes in front, what changes? Show the next stage.
6. What if it goes behind another stick? How many places like that are there? Show the next stage.
7. Which smaller lineups can lead to exactly 2 seen? Show the last stage.
8. Could the same lineup be made in two ways? Why not?
9. So how do you get a count for `size` sticks from the counts for one stick fewer? Ask for the formula.
10. Show `counts`, then step through it. Ask for each sum before the step.
11. Which older rows does each step read? How much do you need to keep?

## Traps

- **One place too few.** The code uses two fewer than the number of sticks. Ask: "Three sticks are standing. How many places are behind one of them?" Let them run `five-three`: it returns less than 35.
- **One place too many.** The code uses the full number of sticks, so the front is counted twice. Ask which places hide the new stick. Let them run `min-size`: it returns 2, not 1.
- **Counting the shortest stick as seen everywhere.** Ask what stands in front of it when it isn't first. Let them run `min-size`: it returns 0.
- **Comparing each stick only with the one just before it.** In 3 1 2, the 2 is longer than the 1 but still hidden. Let them run `example-4`: it returns 4, not 3.
- **Taking the remainder only at the end.** In C++, Java and JavaScript the counts outgrow the number type long before that. Let them run `thirty-one`. In Python the answer is right, but the numbers grow huge.

## Prerequisites

- Filling a grid of answers from smaller answers.
- Factorials: why `n` sticks have `n!` orders.
- Taking a remainder after each addition and multiplication.
