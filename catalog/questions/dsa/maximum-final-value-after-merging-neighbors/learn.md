## Pattern

Find what never changes, here whether a value's position is even or odd. Then a greedy sum is enough.

## Key insight

A merge joins two values whose positions are both even or both odd, and moves the rest two positions left. So the final value holds only values from even positions. The two ends must count, and each one between them can be kept or dropped.

## Questions that lead there

1. Show `question`. Which values can you never remove?
2. How would you find the best result with no cleverness at all? Show `every-order`, then step through it.
3. How fast does the number of orders grow when the array gets two values longer?
4. Number the positions from 0. Take out position 1. Which positions merge, and where does each later value land?
5. So which values can ever be merged with the first one? Show `merges`, then step through it.
6. What would you do with a negative value at position 2? And with a positive one?
7. Which values are in the final sum, then? Do we need to make the merges at all?
8. Show `adding`, then step through it. Why can no order of removals beat this total?

## Traps

- **Adding every even position, negative ones too.** Ask: "Could you have taken that one out?" Let them run `drop-negative-middle`.
- **Always removing the smallest inner value.** Ask which values can still merge afterwards. Let them run `typical-mixed`.
- **Dropping a negative end.** Ask: "Which step could remove the first value?" Let them run `min-negative`.
- **Starting the best result at 0.** In the version that tries every order, every result may be negative. Let them run `example-3`.

## Prerequisites

- Arrays and a single pass over them.
- Even and odd positions, counted from 0.
- Recursion, for the version that tries every order.
