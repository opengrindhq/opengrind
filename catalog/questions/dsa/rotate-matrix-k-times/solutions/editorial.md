## Turn once, K times

One turn is easy to describe: every element takes the next place around its ring. The hard part is that `K` can be 100,000, and so many turns take too long to carry out one by one.

Start with one turn anyway. Take a ring and list its cells clockwise from its top-left corner. Copy the values in that order. Then give each cell the value of the cell before it, and give the first cell the value of the last. Do this for every ring, and repeat the whole thing `K` times.

The picture below turns the fourth example, where `K` is 4. Follow the tinted 1 around the outer ring, and compare the inner ring with the matrix as given.

<figure data-figure="turns"></figure>

This is correct, because it does exactly what the question says. But each turn rewrites up to `M × N` cells, so it takes O(K · M · N) time. With 200,000 cells and 100,000 turns, that is about 20 billion writes. The list of one ring takes O(M + N) space.

The last step shows how much of this is waste. The inner ring has 4 cells, so 4 turns brought every element back to where it began.

## Shift each ring by K

An element never leaves its ring, and each turn moves it one place along. So `K` turns move it `K` places along, and we can make that move in one go.

Full trips around the ring change nothing. If the ring has `size` cells, only the remainder `shift = K mod size` counts. Rings differ in length, so each ring has its own `shift`.

The picture below lists each ring of the fourth example, one side at a time, and then works out its shift. Watch the corners: each one is listed once.

<figure data-figure="list-ring"></figure>

Now fill the ring. The cell at place `q` of the list takes the value from `shift` places back, which is place `(q - shift) mod size`. The `mod` wraps a place before the start round to the end of the list.

The picture below does this on a smaller matrix, the second example, where one ring of eight cells moves two places.

<figure data-figure="write-back"></figure>

This is a cyclic shift: a list moves along by some places, and what falls off the end returns at the start.

### Why it is correct

The list holds each cell of the ring once, in the order the elements move. So one turn is one place along the list, and `K` turns are `K` places. The values are copied before anything is written, so no write can destroy a value we still need.

A matrix has `min(M, N) / 2` rings that move, rounded down. If a single row, column or cell is left in the middle, the loop ends before it, and it stays as it is.

### The trap

Skipping the remainder breaks the code when `K` is larger than the ring. Take the 2 by 3 matrix `[[1, 2, 3], [4, 5, 6]]` with `K = 7`. Its ring has six cells, so 7 turns do the same as 1. Code that splits the list 7 places from its end finds nothing to split, and leaves the ring unchanged.

In C++, Java and JavaScript, `q - shift` can be negative, and so can its remainder. Adding `size` first fixes that, but only because `shift` is already smaller than `size`.

### Cost

Every cell is listed, copied and written once at most, so this takes O(M · N) time, whatever `K` is. The lists hold one ring at a time. The outer ring is the longest, with about `2(M + N)` cells, so the extra space is O(M + N).
