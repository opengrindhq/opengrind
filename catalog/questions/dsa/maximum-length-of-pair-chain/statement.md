Each pair is a list `[a, b]` of two integers with `a < b`.

A pair `[c, d]` can follow a pair `[a, b]` when `b < c`. The second pair has to start strictly after the first one ends, so two pairs that share an endpoint can't be linked. A chain is a list of pairs in which each one follows the one before it.

You may pick any pairs you like, in any order, and you don't have to use them all.

Return the greatest number of pairs that can be in one chain.

## Constraints

- `1 <= pairs.length <= 1000`
- `pairs[i].length == 2`
- `-1000 <= pairs[i][0] < pairs[i][1] <= 1000`
