## Pattern

Find the lowest and the highest value in one pass. Then go through the list again and test each entry against those two.

## Key insight

If any value is smaller than an entry, the lowest value is smaller too. If any value is greater, the highest value is greater too. So an entry counts exactly when it is strictly between the two, and no other value has to be looked at.

## Questions that lead there

1. Show `question`. Pick one entry. What do you have to find in the list to know that it counts?
2. How would you check that for every entry, in the plainest way? Show `whole-list`, then step through it.
3. Stop at the second 4. What did searching the list again tell us?
4. Step to the end and watch the bottom row. Which value is blue whenever anything is blue? Which one is orange whenever anything is orange?
5. So how many comparisons does one entry really need?
6. How do you find those two values in one pass? Show `two-lines`, then step through it. When does a line move?
7. After the last entry, can anything in the list be below the blue line?
8. Show `between`, then step through it. Why does a bar that ends on a line not count?
9. What if every entry is equal? Where are the two lines then?
10. What does this cost in time, and in space?
11. Show `drop-two`, then step through it. Why is the length minus two not the answer?
12. Show `next-door`, then step through it. Where were the values that the red entries needed?

## Traps

- **Dropping one entry at each end.** Ask which entries of 1, 1, 2 should count. Let them run `lowest-repeated`.
- **Looking only at the neighbours.** Ask whether the smaller value has to be right next to the entry. Let them run `typical-mix`.
- **Writing `<=` in place of `<`.** Ask whether a value is smaller than itself. Let them run `example-1`.

## Prerequisites

- Finding the lowest and the highest value of a list in one pass.
- The difference between `<` and `<=`.
