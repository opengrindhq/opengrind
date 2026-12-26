## Keep X and change it by one

There are four spellings and only two effects. The work is to tell which effect each operation has, whichever way it is written.

The first idea is to write out all four cases: `++X`, `X++`, `--X` and `X--`. Compare each operation with them, one by one, and change X when one matches. That is correct. It makes at most four comparisons for each operation, but it is four branches to write, and each one is a chance to slip.

`++X` is called the prefix form and `X++` the postfix form. In many languages they differ in the value they hand back. Here nothing uses that value, so both are the same increment: X goes up by one. In the same way, `--X` and `X--` are the same decrement: X goes down by one.

So one question decides everything: does the operation contain a `+`? If it does, add one. If it doesn't, it must be a decrement, so take one away. This doesn't lower the cost, since every operation still has to be read. It turns four cases into one check.

The picture below walks the first example, `["X++", "X++", "--X", "X++"]`. Watch the arrow: every operation moves X by exactly one cell.

<figure data-figure="walk"></figure>

The third example, `["X--", "X--", "++X", "X--"]`, has the other two spellings. Watch X go below 0 and keep counting.

<figure data-figure="below-zero"></figure>

### Why it's correct

Every operation has two signs of the same kind, both `+` or both `-`. So looking for a `+` anywhere in it separates the increments from the decrements, and never mixes them up. After each operation, `x` holds just what the variable would hold.

At the end, X is the number of increments minus the number of decrements. An increment and a decrement take each other back, wherever they stand in the list. So the same operations in another order end on the same value.

### Three traps

**Reading only the first character.** It works for `++X` and `--X`. But `X++` starts with the letter, so the code takes it for a decrement.

<figure data-figure="first-only"></figure>

The test `dip-below-zero` catches it. For `["--X", "X++"]`, this code returns -2, and the answer is 0.

**Leaving out the postfix form.** Code that skips `X++` returns 0 on the test `postfix-only`, where the answer is 3.

**Stopping at zero.** X is an integer and can be negative. If you hold it at 0, the second example gives 1 and not -1.

### Cost

The loop reads each of the `n` operations once, and each is only three characters long. That is O(n) time. It keeps one number, so it takes O(1) space.
