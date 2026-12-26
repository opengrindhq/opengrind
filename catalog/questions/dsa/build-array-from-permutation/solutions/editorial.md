## Scan for each position

Each number in this array plays two parts. It is a value, and it is also the position of another value. The hard part is to keep the two apart.

Take position 0 of `[3, 1, 0, 2]`. It holds 3, so its answer is the value at position 3. The plainest way to get there is to walk `j` from the front until it reaches position 3, then copy what it finds.

The picture below does that for every position. Watch the crosses, which are looks at the wrong position.

<figure data-figure="scan"></figure>

This is correct, but one walk can cross the whole array. With `n` positions that is up to `n × n` looks, or O(n²) time. The answer takes O(n) space. For 1,000 values that is at most a million looks, which still fits the limit.

## Look up each position

The walk searches for a position we already know. **The value says exactly where to go, and an array can jump there in one step.**

So each answer is two reads. Read `nums[i]` to get a position, `named`. Then read `nums[named]` and add it to `ans`. Watch the grid: it now has one look in each row.

<figure data-figure="jump"></figure>

### Why it's correct

Every value is from 0 to `n - 1`, so every jump lands inside the array. A value may name a later position, an earlier one or its own. The same two reads work for all three, because `nums` never changes.

### The trap: writing into the array you read

It is tempting to save space by writing each answer into `nums`. The picture below shows what goes wrong.

<figure data-figure="overwrite"></figure>

Position 2 holds 0, so it needs the 3 that position 0 was given. That 3 has been overwritten. The test `[1, 2, 0]` catches the same slip: it returns `[2, 0, 2]`, not `[2, 0, 1]`.

### Cost

There are two reads for each position, so the time is O(n). The new array takes O(n) space.

## Encode both values in each slot

Can we do without the second array? Then each slot, the box at one position, must keep its old value and also hold its answer.

There is room for both, because every value is below `n`. **Make each slot its old value plus `n` times its answer.** The remainder by `n` gives the old value back. Dividing by `n` gives the answer.

In the picture below, `n` is 4. Watch slot 0 when slot 2 reads it: it holds 11, but the remainder by 4 is still 3.

<figure data-figure="both-in-one"></figure>

Slot `i` itself needs no remainder when its turn comes, because nothing has changed it yet. The slot it names may have changed, so that read always takes the remainder.

A second pass then divides every slot by `n`.

<figure data-figure="keep-answers"></figure>

Two passes take O(n) time. The extra space is O(1), a few variables. In return, the caller's array is changed, so ask before you do this. The largest slot is below `n × n`, a million here, which fits in a 32-bit integer.
