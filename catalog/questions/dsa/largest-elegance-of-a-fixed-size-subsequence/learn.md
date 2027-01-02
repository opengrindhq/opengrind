## Pattern

Two things pull against each other: a sum, and a count. Start from the largest sum, then raise the count one step at a time at the lowest cost. Keep the best result seen on the way.

## Key insight

For each number of categories, only the most profitable group matters. Start with the k most profitable items. Each swap gives up the smallest repeat and takes the largest item with a new category. That leads to the best group with one more category.

## Questions that lead there

1. Show `question`. Which three items would you take for profit alone? What is their elegance?
2. Show `every-group`, then step through it. How many groups did we try for just five items?
3. Look along one row of the grid. All those groups have the same number of categories. Which one matters?
4. So which group has the most profit of all? What is the only way another group could beat it?
5. You want one more category, but you must keep exactly k items. Which items can go without losing a category?
6. Among those, which costs the least to give up? And what would you take in its place?
7. What order would you put the items in, so that both are easy to find?
8. Show `swap-repeat`, then step through it. Why does the smallest repeat always end up on top?
9. Split any group into the largest item of each category, and the rest. Can it beat the group we hold in either part?
10. Does every swap make the elegance larger? Show `keep-best`, then step through it. What do you have to remember?

## Traps

- **Working out the elegance only at the end.** Ask what it was before the last swap. Let them run `trap-final-only`.
- **Covering as many categories as possible first.** Ask what each new category costs. Let them run `trap-final-only`.
- **Never swapping.** The most profit isn't always the most elegance. Let them run `example-2`.
- **Swapping in an item whose category is already covered.** Ask what the swap gains. Let them run `many-repeats-eight`.
- **Giving up the largest repeat.** Ask which repeat costs the least. Let them run `random-thirty`.
- **Swapping when no repeat is left.** Ask which item could go. Let them run `example-1`.

## Prerequisites

- Sorting a list of pairs by one field.
- A set, to know which categories are covered.
- A stack: the last item put on is the first one off.
