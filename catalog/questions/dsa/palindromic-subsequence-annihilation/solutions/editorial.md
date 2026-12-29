## Subset DP over remaining positions

A long piece scores far more than a few short ones. But taking it can ruin what is left.

The tempting rule is to take the longest piece every time. The picture below runs it on `abbbcacb`. Watch the letters the first piece leaves behind.

<figure data-figure="longest-first"></figure>

The rule scores 30. Two pieces of four letters, `abba` and `bccb`, score 32. So we can't judge a piece by its own score alone. We also need to know what the letters left over are worth.

### Try every order?

We could try every piece, then every piece of what remains, and so on. That is correct, but far too slow. For twelve equal letters there are over 28 billion ways to do it.

Most of that work is repeated. In `abca`, we can take `b` and then `c`, or `c` and then `b`. Both leave the two `a`s. From there, the best way to finish is the same.

**The best score still to come depends only on which letters are left, not on how we got there.** So work it out once for each set of letters, and look it up after that.

The letters closing up changes nothing. They keep their order, so a piece of what is left is also a piece of the original string.

### Only pieces with the first letter

For one set, which pieces do we have to try? Look at its first letter. In the end some piece takes that letter. The order of removals doesn't change the total, so let that piece go first.

So we only try pieces that hold the first letter still here. Each try scores the piece's length squared, plus the best score of the letters it leaves. The set keeps its highest total.

The picture below does this for `aab`. It has a column for each set of letters and a row for each piece. The columns are ordered so that every leftover comes before the sets that need it. A blank `_` is a letter that is gone. Watch the blue box: it is an answer we already have.

<figure data-figure="every-set"></figure>

The whole string gets four tries. Two don't read the same both ways. The other two give 4 + 1 = 5 and 1 + 2 = 3, so the answer is 5.

### Storing a set as a number

Give each letter one bit, which is 1 while the letter is still here. A whole set then fits in one integer, called a bitmask. For `aab`, the first bit is worth 1, the second 2 and the third 4. So the set with both `a`s is 1 + 2 = 3.

Three small steps do the work:

- `mask & -mask` gives the first letter still here.
- `sub = (sub - 1) & rest` moves to the next smaller choice among the other letters, down to none of them.
- `mask ^ piece` gives the letters left over.

Taking letters out always makes the number smaller. So we go through the masks from 1 upwards, and every leftover is worked out before it is needed. This is dynamic programming over subsets, or bitmask DP.

### Why nothing is missed

Any way of removing the string splits its letters into pieces. One of them holds the first letter, and we try every piece that does. The rest is a smaller set, whose best score is already known. So the best split is always among the totals we compare.

Pieces must be allowed to skip letters. Cutting the string into runs of neighbouring letters returns 4 on `example-1`, because `aba` skips over the `c`. The answer is 10.

### Cost

First we check each set once, to see whether it reads the same both ways. That takes O(2^n · n) time.

Then each letter is in one of three places: already gone, in the piece, or left over. That bounds the tries by 3^n, so the time is O(3^n). Fixing the first letter halves it: 12 letters need 265,720 tries. We store one score for each set, so the space is O(2^n), which is 4,096 scores.
