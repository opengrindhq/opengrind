You have `n` items, numbered `1` to `n`, each in its own place. A permutation moves them around: each item goes to one of the places, and no two go to the same one. An item may stay where it is.

Start from any item, go to the item whose place it takes, then to the item whose place that one takes, and so on. You always come back to the item you started from. The items you pass form a cycle, and its length is how many there are. An item that stays in its own place is a cycle of length 1.

<figure data-figure="question"></figure>

Count the permutations of `n` items in which every cycle has length 1, 2 or 3. The count grows fast, so return it modulo `1,000,000,007`, the remainder after dividing by that number.

## Constraints

- `1 <= n <= 100000`
