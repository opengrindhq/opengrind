A row of fish swims from left to right. Fish `i` has size `fishes[i]`, and the fish keep their order in the row.

A fish can eat the fish directly to its right when it is strictly bigger. The eaten fish is removed, and the eater stays where it is. It now faces the fish that was next after the one it ate. A fish never eats a fish to its left, and two fish of equal size can't eat each other.

Eating continues until no fish can eat another. Return how many fish are left.

## Constraints

- `1 <= fishes.length <= 10^5`
- `1 <= fishes[i] <= 10^9`
