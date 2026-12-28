## Pattern

Counting the opposite. Count everything, count what doesn't belong, and take one from the other. Each of the two counts is a formula, so no loop is needed.

## Key insight

Skipping the squares leaves a gap in every row of the table of sizes. With the squares left in, every row of the table has the same places across, so the whole table is one multiplication. The squares have a short sum of their own, and it comes off at the end.

## Questions that lead there

1. Show `question`. Why does the blue shape count and the orange one not?
2. On a board with three rows, in how many rows can a shape of height 2 start?
3. How many places does height 1, width 2 have? Show `every-size`, then step through it. Before each step, ask for the number of places.
4. How many sizes would that visit for `n = 50000`?
5. Show the first stage of `whole-table`. What changed in the table? Why would we count squares that we don't want?
6. What does the first row add up to? Why do the other rows have the same number across? Step on to the whole table.
7. Where are the squares in the table, and what do we do with them? Finish `whole-table`.
8. How many lines do three rows lie between? Show `line-pairs`. How many ways are there to pick two of them?
9. Which pairs of lines give height 1? How does that match the places in the table?
10. What do the squares add up to, from the smallest number of places to the largest? Show `square-count`, then step through it.
11. Why does every box in the last triangle hold the same sum? What does that make for any `n`?
12. How big does the count get, and what does that mean for your code?

## Traps

- **Taking off only the single cells.** Ask whether four cells can also form a square. Let them run `two-by-two`: taking off only the 4 cells gives 5, not 4.
- **Forgetting a border line.** Ask how many lines five rows lie between. Let them run `five-by-five`: with 5 lines each way instead of 6, the formula gives 45, not 170.
- **Returning the full count.** Let them run `modulo-trap`, where the count is above two billion and the answer is its remainder.
- **A negative answer.** In C++, Java or JavaScript, ask what happens when the first remainder is smaller than the second. Let them run `n-4321`.
- **A 32-bit product.** In C++ or Java, ask how big n times n plus 1 gets. Let them run `max-board`.

## Prerequisites

- Loops inside loops, and how their steps multiply.
- Multiplying two counts when each choice of one goes with every choice of the other.
- The remainder operator, and how large a 32-bit integer can get.
