A string of brackets is valid when its brackets pair up: each `(` with its own `)` later on, and no bracket left over. Its depth is the most brackets open at any one point. An empty string is valid and has depth 0.

You get a valid string `seq` made only of `(` and `)`. Split its positions into two groups, A and B. Every position goes into exactly one group. The characters of each group, read in their original order, must form a valid string. A group may be empty.

Choose a split that makes the larger of the two depths as small as possible. Return a list with one value per position: `answer[i]` is 0 if `seq[i]` is in group A, and 1 if it is in group B. If several splits are equally good, return any of them.

<figure data-figure="question"></figure>

## Constraints

- `2 <= seq.length <= 10^4`
- `seq` is a valid string
