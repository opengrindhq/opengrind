## Try every order

We want small letters first. But every small letter we use early is missing from the end, and the end has a rule of its own.

The simplest way is to try every order, from smallest to largest. Walk back from the last letter and count what each ending holds. If two counts are more than `k` apart, that order is out. The first order whose endings all pass is the answer.

The picture below does this for `s = "bbbaaa"` with `k = 2`. Each step makes the ending one letter longer. Watch the counts beside the order.

<figure data-figure="endings"></figure>

It is correct, because no smaller order is skipped. But 30 letters, with four different ones shared out evenly, have about 6 million billion orders. With `M` orders, `n` letters and `L` different letters, this takes O(M · n · L) time. The strings being built take O(n²) space.

## Memoized feasibility over letter counts

Build the string from the front instead. After some letters are placed, the letters left are exactly the ending still to come. So that ending's counts are known before we choose its order.

That means the rule depends only on how many of each letter are left. Call a set of counts **finishable** if its gap is at most `k`, and placing some letter leads to counts that are finishable too. Nothing left is finishable: the string is done.

For two letters, the counts are cells of a grid. Placing an `a` moves up one row, and placing a `b` moves one column left. The picture below settles the cells for `"bbbaaa"`. Each answer comes from a cell settled just before it.

<figure data-figure="finishable"></figure>

Many orders lead to the same counts, so remember each answer and look it up the next time. Remembering the answers of a recursion like this is called memoization, a form of dynamic programming.

If the full counts can't be finished, return `"-1"`. Otherwise, at each position, try the letters from smallest to largest. Take the first one that leaves finishable counts. The picture below builds the answer this way. Watch the third letter, where `a` is refused.

<figure data-figure="build"></figure>

### Why it's the smallest

Each position takes the smallest letter that can still lead to a good string. Any smaller letter there was refused, so no good string has it after the same start. And every choice leaves counts that can be finished, so we never get stuck.

### Where near-misses break

The whole string is a suffix too. For `"aaab"` with `k = 1`, the counts 3 and 1 already break the rule, so the answer is `"-1"`. Code that checks only after placing a letter returns `"aaab"`.

A letter that has run out still counts, as zero. Comparing only the letters present accepts the ending `bb` in the first example, and returns `"aabb"`.

### It never turns back

Suppose the gap is at most `k`, and `k` is at least 1. Place the letter with the most left. If all the counts were equal, the gap becomes 1. Otherwise the gap doesn't grow. So there is always a next step, and **any counts within the gap can be finished**.

If `k` is 0 and there are two or more different letters, placing one letter always breaks the tie. The answer is `"-1"`.

So you could drop the memory. Check the gap of the whole string, then take the smallest letter that keeps the gap within `k`. If no letter does, return `"-1"`. The version with memory doesn't need this proof, and it finds its way just as directly.

### Cost

The search never turns back, so it asks about at most `L` sets of counts for each of the `n` letters. Each question copies or compares `L` counts. That is O(n · L²) time, and O(n · L²) space for the remembered counts. With at most 30 letters and 4 different ones, that is a few hundred steps. The C++ code keeps the answers in an ordered map, which adds a small log factor to each lookup.
