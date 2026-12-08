There are `N` trees standing in a circle, numbered 0 to N-1 in order around the circle. Tree `i` has `fruits[i]` fruit.

A bird has `seconds` seconds to spend. Picking all the fruit on a tree takes 0.5 seconds, no matter how much fruit is there, and a tree can be picked only once. Moving from a tree to a neighboring tree takes 0.5 seconds. The bird may start on any tree and may stop whenever it likes.

Return the most fruit the bird can pick in the time it has.

## Constraints

- `1 <= N <= 10^5`, where N is the length of `fruits`
- `0 <= seconds <= 10^9`
- `0 <= fruits[i] <= 10^4`
