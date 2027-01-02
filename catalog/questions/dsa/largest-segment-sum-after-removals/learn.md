## Pattern

Union-find on the removals run backwards. Removing splits segments; putting numbers back only joins them.

## Key insight

The array before a number returns is the array right after it was removed. So write down the largest sum first, then put the number back and join it with the segments on both sides.

## Questions that lead there

1. Show `question`. Which segments are left after the first removal, and which has the larger sum?
2. With no cleverness, how would you find the answer after each removal? Show `read-again`, then step through it.
3. How many positions does that read in all, for 100,000 numbers?
4. A number leaves the middle of a segment of sum 29. Do you know the sum of each half?
5. Now go the other way. A gap between two segments is filled. What is the new sum?
6. You know every removal before you start. How can you use that?
7. Show `put-back`, up to the start. What is the answer to the last removal? Then step through it.
8. At the last step 9 returns and the largest sum becomes 29. Why is the answer written there 13?
9. Can the largest sum ever go down on the way back? Why not?
10. When a number returns, how do you find the sum of the segment beside it? Show `roots`, then step through it.
11. What goes wrong if you check the left neighbour only? Show `one-side`, then step through it.

## Traps

- **Joining on one side only.** Ask which neighbours of a returning number can already be back. Let them run `left-only-trap`.
- **Writing the answer after the join.** Ask what the array looks like right after the removal. Let them run `example-1`.
- **Adding the sum kept at the neighbour, not at its root.** Ask where the up-to-date sum of a segment is. Let them run `from-the-right`.
- **Keeping sums in 32 bits.** Ask how large a sum can get. Let them run `large-in-order` in C++ or Java.
- **Reading the whole array after every removal.** Ask for the number of reads. Let them run `large-random-order`.

## Prerequisites

- Arrays and a running sum.
- Union-find: parents, roots and joining two groups.
