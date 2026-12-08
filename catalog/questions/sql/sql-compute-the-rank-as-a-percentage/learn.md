## Pattern

Placing each row among the rows of its own group, then turning that place into a share.

## Key insight

A singer's share is the number of other singers in the same part who score strictly lower, divided by the number of other singers in that part. Tied scores do not push anyone down. A part with one singer has nothing to divide by, so it needs its own answer.

## Questions that lead there

1. In the example, take the alto part. How many singers score lower than Ada, and how many other alto singers are there?
2. Bea and Cy both score 85. Should Cy count Bea as lower, or as level with her?
3. Which alto singer has no lower score at all, and what share should that be?
4. For Ada, what do you divide by: all four alto singers, or only the others?
5. Does Fay's share depend on any singer in alto? Which soprano singers set the lower count, and which set the number of others?
6. What would your division give for a part that has only one singer?
7. If each singer had a place inside their part, how would that place match the count of lower scores?

## Traps

- **Counting ties as lower.** They give each singer their own place, even with equal scores. Ask: "Do Bea and Cy get the same share?" Let them run `tied-scores`.
- **Dividing by the whole part.** They divide by the group size, not by the others. Ask: "What is Vic's share if you divide by all five singers?" Let them run `top-and-bottom`.
- **Dividing whole numbers.** Whole-number division drops the fraction. Ask: "What does one divided by three give in your query?" Let them run `four-in-line`.
- **Forgetting the one-singer part.** Dividing by zero gives no answer, not 0.00. Ask: "What should a part with one singer show?" Let them run `lone-singer-part`.

## Prerequisites

- Ranking rows inside a group with a window function.
- Counting rows that meet a test, such as a lower score.
- Dividing one number by another and rounding the result.
- Handling a group that holds a single row.
