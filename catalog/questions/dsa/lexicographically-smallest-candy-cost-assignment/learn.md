## Pattern

A difference array to count range purchases, then a greedy ranking: the most bought candy takes the cheapest cost.

## Key insight

Only how often each candy is bought matters. A triple changes that count in two places, where it starts and just after it ends, so two writes record it. Then the costs go out from the most bought candy to the least, with the lower number first on a tie.

## Questions that lead there

1. Show `question`. How many times is candy 2 bought in all? What is the one fact about a candy that its cost should depend on?
2. How would you count the purchases with no cleverness at all? Show `fill-each-candy`, then step through it.
3. Two candies are bought 11 and 9 times. Which one should get the cheaper cost, and how much would trading the two costs add?
4. Two candies are bought equally often. Does trading their costs change the total? So which one takes the lower cost?
5. Show `hand-out-costs`, then step through it. Before each step, ask which candy comes next.
6. How many writes does the counting make with 100,000 triples that each cover 100,000 candies?
7. Every write in one triple adds the same pieces. Read the row from left to right: where do they appear, and where are they gone?
8. So what two numbers would you write down for one triple, and in which boxes? Show `two-changes`, then step through it. Before the last step, ask what box 4 will hold.
9. Now you have only the changes. How do you get each candy's count back? Work out candies 1 to 4 by hand, then show `add-up` to check.

## Traps

- **Ties to the higher number.** The total is right but the answer isn't the smallest. Let them run `equal-counts-trap`.
- **Taking the pieces off at R.** Ask whether the triple still covers candy R. Let them run `max-x-two-ranges`.
- **Overwriting a box of changes.** Two triples can write to the same box, so a box is added to. Let them run `two-tie-groups`.
- **Returning the candies in order of cost.** The answer holds the cost of each candy, in candy order. Let them run `ends-bought`.

## Prerequisites

- Arrays, and ranges that include both ends.
- Sorting by one value, with a second value for ties.
- Adding up values while walking from left to right.
