Take n distinct items and arrange them. Think of the arrangement as a permutation: start from any item, follow where it moves, then follow the item that now sits there, and so on. You eventually return to the start; the number of steps is the length of that cycle. An item left in place forms a cycle of length 1.

Count the permutations of n items in which every cycle has length 1, 2 or 3. Return the count modulo 1,000,000,007.

## Constraints

- `1 <= n <= 100000`
