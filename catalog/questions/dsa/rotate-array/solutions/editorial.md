## Move one place, k times

Every value has a simple new place, but another value is already sitting there. Moving one without losing the other is the hard part.

The safest way is one small move. Take the last value off the end and put it at the front. Every other value slides one place along. Do that `k` times.

The picture below does this for `nums = [10, 20, 30, 40, 50, 60]` and `k = 8`. Compare the rows for moves 2 and 8.

<figure data-figure="one-move"></figure>

It is correct, but slow. One move shifts all `n` values, so `k` moves take O(n·k) time. With 100,000 values and a `k` near 100,000, that is about 10 billion shifts. The extra space is O(1).

The picture also shows something we will use later. After `n` moves the list is back as it was. So only `k mod n` moves matter, the remainder after dividing `k` by `n`.

## Copy each value to its new place

We don't have to pass through every place on the way. The value at index `i` ends at index `(i + k) mod n`. The `mod` brings an index past the end back round to the front.

So make a new list and write each value once, straight to its final place. Then copy the new list back over `nums`.

<figure data-figure="new-places"></figure>

No two values get the same place, so nothing is written twice. Two passes give O(n) time. The new list costs O(n) space.

### Why not write into nums directly?

It is tempting to drop the new list. The picture below tries it on `nums = [7, 3, 9, 2]` with `k = 2`.

<figure data-figure="lost-values"></figure>

The 7 lands on the 9 before the 9 has moved. When the code gets to that place, it copies 7 again, and the 9 is lost. To work inside one list, no write may destroy a value we still need.

## Reverse the whole list, then the two parts

A swap never destroys anything: both values survive. So look for a way to rotate with swaps alone.

First take off the full turns: `k = k mod n`. Now think of the list as two blocks. The last `k` values must come to the front, and the others must follow. Each block keeps its own order.

Reversing the whole list puts both blocks in the right places, because what was last becomes first. The only damage is that each block reads backwards. Reversing each block on its own repairs that. The picture below shows the three reversals on `k = 8`, which becomes 2.

<figure data-figure="two-blocks"></figure>

A reversal is a run of swaps. Two positions, `i` and `j`, start at the ends of a stretch and move toward each other. If the stretch has an odd length, its middle value stays where it is.

<figure data-figure="swaps"></figure>

### Why it is correct

The whole reversal keeps each block together and changes which one comes first. It also turns the order inside each block around. The second reversal of a block turns its order around again, which restores it. So both blocks end in the right place and in the right order.

### The trap

Skipping `k mod n` breaks this. On `nums = [1, 2, 3]` with `k = 7`, "the first 7 values" doesn't exist. Take the remainder first and `k` is 1. If the remainder is 0, the first block is empty. The other block is the whole list, so the second whole reversal undoes the first, and the list is unchanged.

### Cost

The first reversal makes about `n / 2` swaps. The two smaller ones make about `n / 2` between them. That is O(n) time. Only a few positions are stored, so the space is O(1).
