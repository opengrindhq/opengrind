## Pattern

One pass over the points, counting how many earlier ones sit on each spot a partner could be on.

## Key insight

Fix how `k` splits between x and y, and only one spot fits. XOR undoes itself, so the partner's x is our x XOR the x part, and the same goes for y. There are only `k + 1` splits to try.

## Questions that lead there

1. Show `question`. What is the distance between point 0 and point 1?
2. How would you count the pairs with no cleverness at all? Show `every-pair`, then step through it.
3. Points 1 and 3 are one step apart in x and in y. Why is their distance 4 and not 2?
4. How many pairs is that for 50,000 points?
5. Take the point (1, 3). If its x part is 1 and `k` is 2, what must the y part be?
6. Show `one-spot`, one stage at a time. How many values of x give an x part of 1?
7. How do you get that x without searching the row?
8. How many splits does `k` have, and how many spots does each one leave?
9. What would you need to know about each of those spots? Show `ask-spots`, then step through it.
10. The first point finds nothing, yet it is in two pairs. Who counts them?
11. Should a point join the counts before or after its own lookups? Try `k = 0`.

## Traps

- **Recording the point before its lookups.** Ask: "When k is 0, which spot does a point ask about?" Let them run `zero-k-distinct`.
- **Counting each point against every point, itself included, then halving.** Ask: "When k is 0, does a point match itself?" Let them run `zero-k-same-spot`.
- **Remembering only that a spot is taken.** Ask: "What if two earlier points share that spot?" Let them run `mixed-duplicates`.
- **Using ordinary subtraction for the distance.** Ask: "What is 1 XOR 2?" Let them run `diagonal-line`.
- **Missing the last split.** Ask: "Can the whole of k come from x?" Let them run `mixed-duplicates`.

## Prerequisites

- XOR of two numbers, bit by bit.
- Reading and updating a dictionary or map by key, and what a lookup costs.
