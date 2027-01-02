## Look back at every earlier value

Every neighboring sum must leave the same remainder, but nobody tells us which one. Picking values one by one is hard while that is open.

So fix it first. There are only `k` possible remainders, from 0 to `k - 1`. Take each as the **target**, solve the question for that target alone, and keep the best answer over all of them. We call a subsequence that is valid for the target a **chain**.

For one target, go through the values in order. Each value asks: what is the longest chain that ends with me? It looks at every earlier value. If the two add up to the target remainder, it can join the chain ending there and make it one longer. If no earlier value fits, it is a chain of 1.

The picture below runs this on `[7, 5, 6, 8]` with `k = 3`. Grey boxes are the ones each value looks back at, and blue is the one it extends.

<figure data-figure="every-earlier"></figure>

This is correct, because a chain's last value must follow some earlier value, and all of them were tried. But the looking back is slow. For 1,000 values it takes about 500,000 checks for each target, and there can be 1,000 targets. That is O(k × n²) time and O(n) space.

## Keep one box for each remainder

Say the target is 2 and `k` is 3. A value that leaves 0 must follow a value that leaves 2, because 2 + 0 leaves 2. Which value it was doesn't matter. Only the remainder does.

So two chains ending on the same remainder can be continued in exactly the same ways. We only need the longer one. Keep one box for each remainder, holding the longest chain so far that ends on it.

Now a value `v` with remainder `m` does no searching:

1. The value before it must leave `(target - m) % k`. Read that box.
2. Add one, for `v` itself. A box that says 0 means no such value has come yet, so `v` starts a chain of 1.
3. Put the result in box `m`, if it is longer than what is there.

The picture below runs this on the same four values. Watch the arrow: it runs from the box read to the box for the value's own remainder. When a value must follow its own remainder, the two are the same box, and no arrow is drawn.

<figure data-figure="one-box"></figure>

The lengths in the grid match the ones from before. Only the work to find them changed. Solving for each value from answers already stored is dynamic programming.

### Why nothing is missed

Take the longest chain for its target. Each value in it reads the box for the remainder before it. By then that box holds a chain at least as long as the part of ours that came earlier. So the last value's box ends up at least as long as the whole chain. Every target is tried, so the right one is among them.

Each target must start with empty boxes. A length from target 0 counts sums that leave 0, which are no use to target 1. Carrying the boxes over returns 6 on `[7, 5, 6, 8]`, more than the number of values.

Mind the subtraction too. `target - m` can be negative, and in C++, Java and JavaScript `%` then gives a negative result, which is no box at all. Add `k` and take the remainder again.

### Cost

Each target takes one pass over `n` values, with constant work for each, plus `k` boxes to clear and read at the end. That is O(k × (n + k)) time. Only one target's boxes are kept at a time, so it is O(k) space.
