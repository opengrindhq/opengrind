## Pattern

Split a count into independent parts, then build one part's count from the counts of shorter ones. This is dynamic programming along a line.

## Key insight

The two sides never affect each other, so the answer is one side's count times itself. On one side, the last plot is empty or has a house. So each count is the sum of the two counts before it.

## Questions that lead there

1. Show `question`. Which houses can block each other, and which can't?
2. Suppose the north side is already filled. Does that change what the south side can do?
3. Show `both-sides` with one street, then one north side, then every street. How do the two counts combine, and why?
4. So what is the only thing left to count? Can you list every way to fill one side with 3 plots?
5. Show `last-plot` with all the ways. What are the two choices for the last plot?
6. Show the group with an empty last plot. What is left when you cover it?
7. Show the group with a house. Why is the plot before it crossed out? What is left now?
8. Show `choices`, then step through it. What does each grey circle stand for? Which question is asked twice?
9. How would that grow for 100 plots? What would save the work?
10. Show `two-counts`, then step through it. Which two counts does each new one read? Why can the older ones go?
11. How many ways are there to fill a side with no plots? Why is it one, not zero?
12. The loop keeps every count small. Is the answer still small after the last multiplication?

## Traps

- **Adding the two sides.** Ask how many south sides fit one north side. Let them run `example-1`, where doubling one side's count gives 10.
- **Only the house's own plot is closed.** Ask what may stand right before a house. Let them run `two-plots`, where that mistake gives 16.
- **Starting the counts from 1 and 1.** Ask for both ways to fill a single plot. Let them run `one-plot`, where that start gives 1.
- **No remainder after the last multiplication.** Ask how large the product can get. Let them run `square-over-modulus`.
- **Plain recursion on a long street.** Ask how often a short side is counted. Let them run `hundred-plots`, which is too slow for it.

## Prerequisites

- A function that calls itself, and where it stops.
- A loop that carries two values from one pass to the next.
- Remainders: reducing along the way doesn't change the final remainder.
