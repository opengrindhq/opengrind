## Pattern

A running maximum: keep the largest number read so far, and compare each new number with it alone.

## Key insight

A number that has lost one comparison can't be the largest, so it can be forgotten. Only the winner has to meet the next number.

## Questions that lead there

1. Show `question`. How do you know that 7 is the largest? What did you compare it with?
2. What must be true of the largest number, compared with the other two?
3. How would you check one number with that rule? When can you stop checking it early?
4. Show `each-checked`, then step through it. Before each step, ask whether this number will be crossed out.
5. Look at the grid. Which pairs of numbers were compared twice?
6. After 7 beats 3, is there any reason to look at 3 again?
7. So how many values do you have to keep while you read the numbers?
8. Show `carry-best`, then step through it. Before each step, ask whether the line will rise.
9. 5 was never compared with 3. Why is that safe?
10. What happens when the new number equals the best?

## Traps

- **Starting the best at zero.** Ask what the answer should be when all three numbers are negative. Let them run `all-negative`.
- **Leaving out the third number.** Ask which numbers the code has looked at. Let them run `third-wins-trap`.
- **Looking for a number strictly larger than both others.** Ask what happens when two numbers tie at the top. Let them run `tied-top` and `tied-middle`.

## Prerequisites

- Comparing two integers, negative ones included.
- An `if` that updates a variable.
