You are given a list `pairs`. Each pair is `[a, b]`, two integers with `a < b`.

A pair `[c, d]` can follow a pair `[a, b]` when `b < c`: it starts strictly after the other one ends. So `[3, 4]` can follow `[1, 2]`, but `[2, 3]` can't. A chain is a list of pairs in which each pair after the first can follow the one before it.

<figure data-figure="question"></figure>

You may use the pairs in any order, and you don't have to use them all. The same pair can appear more than once in `pairs`.

Return the greatest number of pairs that one chain can hold.

## Constraints

- `1 <= pairs.length <= 1000`
- `pairs[i].length == 2`
- `-1000 <= pairs[i][0] < pairs[i][1] <= 1000`
