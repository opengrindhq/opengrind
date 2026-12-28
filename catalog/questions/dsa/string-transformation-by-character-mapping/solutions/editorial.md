## Check a letter mapping

A move changes every copy of a letter at once. So letters can be merged, but equal letters can never be split again. Trying every sequence of moves is hopeless: each move has 26 × 25 choices. Instead, let's ask what could go wrong.

### Each letter needs one target

Each position pairs a letter of `source` with the letter it must become. Write that down in a table, and look it up when the letter comes back. The picture below does this for `aab` and `xyz`. Watch the second `a`.

<figure data-figure="clash"></figure>

The two copies of `a` need different letters, but they always move together. So the answer is `false`.

The other way round is fine. In `xyz` and `yzz`, both `y` and `z` end as `z`, and merging them is allowed.

### The order of the moves matters

Say every letter has one target. Can we now just make the moves? Here is that idea on `abca` and `bcab`. Watch the middle row lose its letters.

<figure data-figure="fused"></figure>

A letter must not land on one that still has to move. Often a good order exists. For `xyz` and `yzz`, move `y` to `z` first, then `x` to `y`.

In `abca` no order works, because the needed moves form a loop: `a` to `b`, `b` to `c`, `c` to `a`. Each letter waits for the next one to leave.

A free letter solves it: **park one letter of the loop on a letter the target never uses**. The loop opens into a line, and a line can be moved from its end.

<figure data-figure="parked"></figure>

### So the answer is a count

We never have to make the moves. Check that each letter has one target. Then count the letters that the target uses. If fewer than 26, one is free.

<figure data-figure="check"></figure>

### When no letter is free

If the target uses all 26 letters, each of them comes from its own source letter. So the source holds all 26 too, each with a different target.

Now any move puts a letter on top of another one with a different target. They can never be split, so not even one move is allowed. The answer is `true` only if the strings are already equal.

<figure data-figure="none-free"></figure>

### Why one free letter is always enough

If the free letter isn't in the string, park on it as above. Once the loop is done it is empty again, ready for the next loop.

The free letter may itself be in `source`. It has a target, but no letter must become it. Follow its needed moves. If they reach an end, make them from that end backwards, and the letter leaves the string.

If they run into a loop instead, some letter of the loop has the same target as the last letter before the loop. Merge those two. They needed the same letter anyway, and the loop is now open.

### Two easy mistakes

Compare the lengths first. For `ab` and `abc`, reading pairs stops at the shorter string and never sees the `c`.

Check for equal strings before counting. The whole alphabet to itself needs no moves, so it is `true` with no letter free.

### Cost

One pass fills the table and one pass counts the target's letters, so the time is O(n). The table and the set hold at most 26 letters each, so the space is O(1).
