## Try every order of the pieces

The pieces of `s` can go in any order, and only some orders may spell `t`. We don't know which.

The simplest way is to try them all. Cut `s` into pieces of `size = len(s) / k` letters. Join the pieces in each order, and compare the result with `t`.

The picture below runs this on the first example. Each row of the grid is one order of the three pieces.

<figure data-figure="every-order"></figure>

It is correct, because no order is skipped. But `k` pieces have `k × (k - 1) × … × 1` orders, written `k!`. Ten pieces already give more than 3 million. Joining and comparing takes O(n) each time, for strings of `n` letters, so this is O(k! × n) time. It keeps the pieces and one joined string, which is O(n) space.

## Count the pieces of each string

We don't need to find the order. Cut `t` into pieces of the same length. To spell `t`, each of its pieces must be an equal piece of `s`, and each piece of `s` is used once. Where a piece sat in `s` doesn't matter. Only how many copies there are does.

So keep one count for each different piece, in a hash map from piece to count. A piece of `s` adds one: a copy to use. A piece of `t` takes one away: a copy used. The answer is `true` exactly when every count ends at zero.

The picture below runs this on `s = "abcdabef"` and `t = "efabcdab"`. Watch `ab`: it goes up to 2, and `t` uses both copies.

<figure data-figure="balance"></figure>

### Why it's correct

If every count is zero, each piece of `t` has its own equal piece in `s`. Put the pieces of `s` in that order and they spell `t`.

If a count is below zero, `t` needs a copy that `s` doesn't have. If a count is above zero, `s` has a copy that `t` has no place for. Either way, no order works.

### The trap: checking without counting

It is tempting to check only that each piece of `s` appears somewhere in `t`. Try it on `s = "abab"` and `t = "abba"` with `k = 2`.

<figure data-figure="any-copy"></figure>

Two pieces of `s` were matched with one piece of `t`. Counting catches it, on the same strings:

<figure data-figure="short-of-copies"></figure>

Comparing letter counts doesn't help either. The two strings always use the same letters, so that check always says yes. The letters inside a piece can't move, so a piece must match as a whole.

### Cost

Cutting the strings reads each letter once. Looking a piece up reads its letters a fixed number of times on average, and all the pieces together have `2n` letters. So this is O(n) time, however large `k` is. The pieces and the counts take O(n) space.

Sorting both lists of pieces and comparing them also works. It does extra comparisons to put the pieces in order, which we don't need.
