A string of brackets is valid when every `(` has a matching `)` after it and the pairs are nested cleanly inside one another. The depth of a valid string is the most brackets open at any one point. Two valid strings written side by side have the larger of their two depths.

You get a valid string `seq` made only of `(` and `)`. Split the positions of `seq` into two groups, A and B. Every position goes into exactly one group, and the characters of each group, read in their original order, must also form a valid string. A group may be empty, and it then has depth 0.

Choose a split that makes the larger of the two depths as small as possible. Return it as a list with one value per position: `answer[i]` is 0 if `seq[i]` is in group A and 1 if it is in group B. More than one split can be correct.

## Constraints

- `2 <= seq.length <= 10^4`
- `seq` is a valid string
