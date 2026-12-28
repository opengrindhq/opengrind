There are `n` fish in a row, all facing right. They are numbered from 0 on the left, and fish `i` has size `fishes[i]`.

A fish can eat the fish directly to its right if it is strictly bigger. The eaten fish leaves the row. The eater keeps its size and its place, and now faces the next fish still in the row.

A fish never eats a fish to its left. Two fish of the same size can't eat each other.

Eating goes on until no fish can eat another. Return how many fish are left. The order of the meals doesn't change this number.

<figure data-figure="question"></figure>

## Constraints

- `1 <= fishes.length <= 10^5`
- `1 <= fishes[i] <= 10^9`
