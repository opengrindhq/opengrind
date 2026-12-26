## Scan every block of three

A string can hold many good blocks, and the largest can sit anywhere. We have to look at them all, but we don't have to remember them all.

### The plain way

Read the block at every start and write down each good one. Then go through that list and pick the largest. A string of `n` digits has `n - 2` starts, so this takes O(n) time. But in a string like `"0000000"` every block is good. The list can grow almost as long as the string, which is O(n) space.

### One value is enough

Once a larger good block turns up, a smaller one can never be the answer. So one value, `best`, can replace the whole list. The time stays O(n). What we save is the space.

At each start, check whether the three digits are equal. If they are, compare the block with `best` and keep the larger of the two. A tie changes nothing. This is a sliding window of fixed size: the same block of three, moved along one digit at a time.

The picture below runs this on `"1222333111"`. Watch `222`: it is the best for a while, then it loses its place.

<figure data-figure="scan"></figure>

### Why it never misses

Every block has a start, and the loop tries every start from 0 to `n - 3`. After each step, `best` is the largest good block read so far. After the last start, that covers the whole string.

Comparing the blocks as text is safe because they all have the same length. Text of equal length made of digits sorts in the same order as the numbers. It also keeps the zeros: on `"9000"` the answer is `"000"`, not `0`. If no block is good, `best` is still empty, and the empty string is what the question asks for.

### Two near-misses

The first is stopping at the first good block. On `"1113330"` that returns `"111"`, but `"333"` comes later.

The second is measuring runs of equal digits and keeping only those of length three. The picture below tries it on `"1444402"`. Watch what the run of four holds.

<figure data-figure="long-run"></figure>

A good block doesn't need different digits around it. Our loop checks each start on its own, so it finds the blocks inside a longer run.

### Cost

There are `n - 2` starts, and each takes a fixed amount of work: at most two checks for equal digits and one comparison of three digits. That is O(n) time. We remember one block of three digits, so the space is O(1).
