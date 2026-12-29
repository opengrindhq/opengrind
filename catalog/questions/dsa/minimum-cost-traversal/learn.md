## Pattern

Dynamic programming with two states: one running total for each array you could be standing on.

## Key insight

Two walks that stand on the same array at the same index have the same choices left, at the same prices. Only the cheaper one can matter. So one total for each array is enough.

## Questions that lead there

1. Show `question`. What does the tinted walk pay, and where does the switch cost come in?
2. How would you find the smallest total with no cleverness at all? Show `every-walk`, then step through it.
3. How many walks are there for 3 indexes? For 20?
4. At the last step, compare the rows `a, a` and `b, a`. Why does one of them cost more in both columns?
5. So which walks could you have stopped early?
6. Could you keep just one walk, the cheapest so far? Show `one-total`, then step through it.
7. What did that rule throw away at index 1?
8. So how many totals must you keep at each index, and what does each one mean?
9. You want to stand on `a` at the next index. Where could you be coming from, and what does each way cost?
10. Show `two-totals`, then step through it. When does the total for `a` get ahead?
11. Which earlier totals does a new one read? What does that say about space?

## Traps

- **Doing whatever is cheaper right now.** Ask: "What if the other array is cheap for a long stretch ahead?" Let them run `greedy-trap`.
- **Mixing up the two switch costs.** Going into array a means coming from the other array. Ask which cost that is. Let them run `example-2`.
- **Replacing one total before working out the other.** The second then reads a total that already includes this index. Let them run `example-1`.
- **Returning only one of the totals.** The last pick can be on either array. Let them run `example-3` and `example-2`.
- **Charging a switch at the start.** There is no pick before index 0. Let them run `example-1` and `example-2`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running total.
- Recursion, for the first approach.
