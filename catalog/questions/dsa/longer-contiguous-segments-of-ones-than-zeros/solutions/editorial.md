## Walk from every start

The string can hold many blocks, and we don't know where the longest ones are. We need two lengths: the longest block of 1s and the longest block of 0s.

The simplest way is to try every start. From each position, walk right while the character stays the same, and count the length. Keep one longest length for 1s and another for 0s. At the end, compare the two.

The picture below does this on the first example, `0111001`. The grid has a row for each start and a column for each position. Look down the columns: the walks from positions 2 and 3 count 1s that the walk from position 1 already counted.

<figure data-figure="every-start"></figure>

This is correct, because every block is measured from its first character. But a long block is read again from each position inside it. A string of `n` equal characters takes about n²/2 reads, so the time is O(n²). The space is O(1). With at most 100 characters this still runs quickly, but the repeated reading is easy to avoid.

## Track the longest block for each character

A walk that starts inside a block misses the character before it. The walk from the block's first character reaches the same end, so it is always longer. The inside walks can be skipped.

So read the string once and keep `run`, the length of the block that ends at the character just read. If this character matches the one before, `run` grows by 1. If it differs, a new block starts, and `run` goes back to 1.

After each character, compare `run` with the longest length for that character. The code keeps the two lengths in `longest`: `longest[1]` for 1s and `longest[0]` for 0s.

The picture below runs this on the same example. Watch the grid: each match crosses out one walk we no longer need.

<figure data-figure="one-pass"></figure>

### Why it is correct

At the last character of a block, `run` is the block's full length. We compare after every character, so every block is counted at its full length, including one that reaches the end of the string. Both lengths begin at 0, which is right for a character that never appears.

### Traps

**Counting totals.** It is tempting to count all the 1s and all the 0s. The picture below tries that on `1000111`. There are four 1s and three 0s, but the longest blocks are both 3 long, so the answer is `false`.

<figure data-figure="totals"></figure>

**Ties.** The 1s must be strictly longer. On `1100` both longest blocks are 2 long, so the answer is `false`. Comparing with `>=` returns `true`.

**Updating too late.** Some versions update `longest` only when the character changes. In `1111` it never changes, so the one block is never counted.

### Cost

Each character is read once with constant work, so the time is O(n). We store only a few values and two lengths, so the space is O(1). Reading a string this way, with one value for the part ending here and another for the best so far, is often called a running count.
