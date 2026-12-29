## Try every block

Several blocks may be deletable from the front, and it isn't clear which one to pick. The block you delete now decides which letters start the string next.

The simplest way is to try them all. For each block size up to half of what is left, compare the block with the letters right after it. If they are the same, delete the block and solve what is left in the same way. Deleting everything at once is always allowed, so every string takes at least 1 operation. Keep the largest total.

The picture below does this for `aaaabab`. Each line names the block deleted, and each box fills in once the boxes under it are done. Watch the second branch: every box in it was already solved in the first.

<figure data-figure="every-block"></figure>

This is correct, because every sequence of operations starts with one of these moves. But the same endings are solved again and again. On a run of equal letters, one more letter nearly doubles the work. The time is O(2ⁿ), and the copies of the string take O(n²) space.

## Best count from each place

Every deletion takes letters from the front. So what is left is always an ending of the string: all the letters from some place on. A string of `n` letters has only `n` endings, so there are only `n` answers to find.

Call `best[i]` the most operations for the letters from place `i` on. It starts at 1, for deleting them all. A block of `size` letters that works leaves the ending at `i + size`, so it gives `1 + best[i + size]`. That ending starts later. If we go from the last place to the first, its answer is ready.

One cost remains: testing the blocks. With 4,000 letters there can be 4 million blocks to test. Comparing them letter by letter could take over 2 billion looks.

### Count the matching letters once

A block of `size` letters works at place `i` when the string reads the same from `i` and from `i + size`, for at least `size` letters. So we want one number for every two places: how many letters match, reading from both at once.

That number needs only one look. If the letters at `i` and `j` differ, it is 0. If they are the same, it is 1 more than the number for `i + 1` and `j + 1`. This count is called the longest common prefix of the two endings.

The picture below fills the counts for `aaaabab`, from the bottom row up. Watch the blue cell, which each longer match builds on.

<figure data-figure="matches"></figure>

### Test every block with one look

Now each block is one comparison. Is the count for `i` and `i + size` at least `size`?

The picture below works out `best` from the last place to the first. Purple is the block being tested. The letters after it are green when they repeat it, and red when they don't.

<figure data-figure="best-from-the-back"></figure>

Building each answer from the answers of shorter endings is called dynamic programming. A row of counts needs only the row below it, so the code keeps two rows, `match` and `below`.

### Why no fixed rule works

It's tempting to always delete the longest block. On `aaaa` that gives 3: `aa`, then `a`, then `a`. One letter at a time gives 4.

Always deleting the shortest block fails too. The picture below runs it on `aabaab`, where the answer is 3.

<figure data-figure="shortest-first"></figure>

So each place has to compare every block that works. That is also why nothing is missed: `best[i]` looks at every first move, and each move leads to an ending whose answer is already right.

### The traps

A match must be at least as long as the block. Checking only that both copies start with the same letter gives 4 on `aabaab`, not 3. A longer match is fine too: asking for exactly `size` gives 3 on `aaaa`, not 4.

### The cost

There are about n²/2 pairs of places and n²/4 blocks to test, with constant work for each. So the time is O(n²). The two rows and `best` take O(n) space.
