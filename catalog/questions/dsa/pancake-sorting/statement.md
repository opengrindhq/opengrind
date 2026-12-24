You have a stack of `n` plates, numbered `1` to `n`, each number once. The list `arr` gives the numbers from top to bottom, so `arr[0]` is the top plate.

A flip picks a number `k` from `1` to `n` and reverses the order of the top `k` plates. The plates below them don't move. For example, a flip with `k = 3` turns `[3, 2, 1, 4]` into `[1, 2, 3, 4]`.

Use flips to put the plates in order, with `1` on top and `n` at the bottom. Return the `k` of each flip, in the order you made them.

<figure data-figure="question"></figure>

You may use at most `10 * n` flips. Any list of flips that puts the plates in order is accepted, and it need not be the shortest. If the plates are already in order, an empty list is enough.

## Constraints

- `1 <= arr.length <= 100`
- `1 <= arr[i] <= arr.length`
- All values in `arr` are different.
