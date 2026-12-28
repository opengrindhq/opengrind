## Pattern

Counting with a rule that several children can break. Count everything, take away what breaks the rule, then correct for what was taken away twice. This is called inclusion-exclusion.

## Key insight

Without a limit, the number of splits has a formula. A child who breaks the limit has at least `limit + 1` candies, so hand those over first and share the rest freely. The same formula then counts the splits to remove. A split with two children over is removed twice, so it goes back in once.

## Questions that lead there

1. Show `question`. Why are 3, 3, 1 and 1, 3, 3 two different ways?
2. Once two children have their candies, how much choice is left for the third?
3. Show `every-split`, then step through it. Before the row for 1, ask whether the other two can share 7 and stay within 3.
4. How many cells does that triangle have for a million candies?
5. Where do the red cells lie, and how do you describe each corner in words?
6. Show `one-corner` up to the first part. How many cells are in the triangle, without counting them one by one?
7. Show the next part. If the first child already holds 4, what is left to decide?
8. Show `four-counts`, then step through it. After the three corners are taken away, ask why the count is 0 and not 3.
9. Which children are over the limit in a red cell? How many such pairs of children are there?
10. Show `every-kind`, one row at a time. Before the third row of counts, ask how many pairs three children make.

## Traps

- **Stopping after the three corners.** Ask: "How often did you take away a split with two children over?" Let them run `trap-two-over`, where it gives -2, not 1.
- **Forgetting the split with all three over.** Ask what a split like 2, 2, 2 counts for when the limit is 1. Let them run `cap-too-tight`, where it gives 15, not 0.
- **Handing over the limit instead of one more.** Ask: "Is a child with exactly the limit breaking the rule?" Let them run `one-candy`, where it gives 0, not 3.
- **Using the formula when candies left is negative.** Ask how many ways there are to share a negative number of candies. Let them run `example-2`, where it gives 0, not 15.
- **Not checking the third child in the loop.** Let them run `example-1`, where it gives 16, not 6.
- **A 32-bit count.** Let them run `limit-at-top`, where the answer is about 500 billion.

## Prerequisites

- Nested loops.
- The sum 1 + 2 + ... + n and its formula.
