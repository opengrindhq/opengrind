## Extend every earlier pair

Dropping a number makes two others neighbours, so every choice changes the sums. There are far too many lists to try them all.

But to extend a good list we need only two facts about it. What is its last number, and are its sums even or odd? So for each number, keep two lengths:

- `even`: the longest good list ending here with every sum even.
- `odd`: the longest good list ending here with every sum odd.

A number alone is a list of one, so both start at 1. Then look at every earlier number. If the two make an even sum, this number can extend that one's `even` list. If they make an odd sum, it can extend that one's `odd` list.

The picture below runs this on `[5, 2, 8, 7, 4, 1]`. Green marks the earlier lengths an even sum can extend, and orange those an odd sum can.

<figure data-figure="ending-here"></figure>

Filling in an answer for each position from earlier ones is called dynamic programming. It is correct, because every good list ends at some number. But each number looks back at all the earlier ones. That is O(n²) time and O(n) space. With 200,000 numbers it means about 20 billion pairs, which is too slow.

## Count parities and parity blocks

A number's parity is whether it is even or odd. Two numbers make an even sum exactly when their parities match.

Take three kept numbers in a row, `a`, `b` and `c`. If `a + b` and `b + c` are both even, all three have the same parity. If both sums are odd, `a` and `c` each differ from `b`, so they match each other. That leaves only three kinds of good list:

- all even numbers,
- all odd numbers,
- numbers that switch between even and odd every time.

The longest list of each kind is easy to find. For the first two, keep every even number, or every odd one. For the third, cut `nums` into blocks: stretches of neighbours with the same parity. Keep the first number of each block.

The picture below grows all three lists in one pass over the same example. Watch 8: it follows another even number, so the switching list leaves it out.

<figure data-figure="three-lists"></figure>

The counts end at 3, 3 and 5, so the answer is 5.

### Why nothing is longer

The first two lists already hold every number of their kind. A switching list can't keep two numbers from one block. Between them it would need a number of the other parity, and a block has none. So it has at most one number for each block, and we keep exactly one.

All three counts matter. On `[2, 4, 1, 6, 8, 10, 12]` there are only 3 blocks, but the six even numbers make a list of 6. On `[1, 2, 1, 2, 1, 2, 1]` the larger parity count is 4, but the whole list switches, so the answer is 7.

Count blocks, not changes. The first block starts without a change before it. The code sets `previous` to -1, which matches no parity, so the first number always opens a block.

### Cost

Each number is read once, with constant work, so this is O(n) time. Only three counts and the previous parity are stored, so it is O(1) space.
