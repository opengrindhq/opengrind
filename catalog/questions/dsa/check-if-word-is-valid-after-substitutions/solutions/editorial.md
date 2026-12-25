## Take out blocks in passes

An insertion can land inside an older block and split it. So the three letters of one block may end up far apart.

Some blocks are still whole, though. Look for `a`, `b`, `c` side by side. Anything inserted inside a block is made of whole blocks, so it starts with `a` and ends with `c`. If an `a` sits right before a `b`, then nothing went between them: it is that `b`'s own `a`. In the same way, a `c` right after a `b` is that `b`'s own `c`. The three letters are one block. Taking them out undoes one insertion, so the rest can be built exactly when the whole word could.

Read the word and take out every such block. Then read what is left and do it again, until a pass finds nothing. If no letters are left, the answer is `true`.

If letters are left, the answer is `false`. The block inserted last is never split, so a word that can be built always has one whole block to take out.

The picture below runs this on the third example, `ababcc`. Watch the outer block: its letters touch only after the inner one is gone.

<figure data-figure="passes"></figure>

One pass is not enough, and neither is taking out a single block. Both leave `abc` here and wrongly answer `false`.

The cost is the rereading. When each block sits inside the next, a pass takes out only one. A word of `n` letters then needs `n / 3` passes over what is left, so this is O(n²) time. The shortened copies take O(n) space.

## One pass with a pile of waiting letters

Taking out a block changes nothing to its left. So why go back to the start? Keep the letters read so far that are not in a finished block, and carry on from there.

Keep them in a pile, newest on top. For each letter:

1. Put it on top of the pile.
2. If the top three letters now read `a`, `b`, `c` from the bottom up, take all three off.

At the end, the answer is `true` exactly when the pile is empty.

Watch the two `c`'s in the picture below. The second one meets an `a` and a `b` that were read long before it.

<figure data-figure="pile"></figure>

A pile where you add and take only at the top is called a stack.

### Why it is correct

The pile never holds a whole block after a step. So when a new letter lands, a block can only appear if it ends on that letter. That is why the top three are enough, and no block is missed.

At the end the pile is what the passes would leave: the word with whole blocks taken out, and none still to take. Letters left over mean `false`.

### Two near misses

**Checking for one of each letter.** The top three must be in order. In the second example, `cab`, all three letters are there, but they are not a block. A check that ignores the order would wrongly answer `true`.

<figure data-figure="wrong-order"></figure>

**Only counting.** Equal counts say nothing about which letters touch. The word `aabbcc` passes every count, but it holds no whole block.

<figure data-figure="only-counting"></figure>

Also check that the pile has three letters before you look at the third from the top. The word `c` can break code that doesn't.

### Cost

Each letter goes on the pile once and comes off at most once, and each step looks at three letters. That is O(n) time. A word of only `a`'s stays on the pile whole, so it takes O(n) space.
