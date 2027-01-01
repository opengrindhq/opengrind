## Pattern

Count matching halves with a hash map. Break the shape into two equal parts, count how often each part appears, then count the ways to choose two.

## Key insight

A rectangle is two upright sides with the same bottom and top, in different columns. If `k` columns have the same side, they make `k × (k - 1) / 2` rectangles.

## Questions that lead there

1. Show `question`. What makes four of these points a rectangle?
2. How would you count them with no cleverness at all? Show `every-four`, then step through it.
3. How many groups of four is that for 1,000 points?
4. Look at one column of points. Which part of a rectangle could two of them be?
5. What must another column have to complete that rectangle?
6. So what is worth remembering about each column? Show `shared-sides`, then step through it, asking what each count will become.
7. If three columns have the same side, how many rectangles do they make? Let the learner answer before showing `any-two`.
8. And for four columns? For `k`?
9. Show `add-up`, then step through it. Why does a side found in only one column add nothing?
10. Which input gives the most sides to record?

## Traps

- **Adding 1 for each shared side.** Ask how many rectangles three equal sides make. Let them run `five-columns-shared`: the answer is 10, and this slip gives 1.
- **Not sorting the heights in a column.** The same side is then recorded in two orders. Let them run `reordered-square`, where the slip gives 0.
- **Counting a side by its length.** Two sides of the same length at different heights don't line up. Let them run `three-by-three-grid`: the answer is 9, and this slip gives 18.

## Prerequisites

- Hash maps, with two values together as a key.
- Every two items of a list with two nested loops.
- How many ways there are to choose 2 things out of `k`.
