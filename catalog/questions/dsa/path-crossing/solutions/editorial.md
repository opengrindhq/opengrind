## Scan the visited list

Keep every square the walker has stood on, starting with the origin. Before each step lands, search the list for the new square. If it's there, the walk has crossed itself.

Each search can look at every earlier square, so with `n` steps the work adds up to about `n²` checks. That's correct and simple, and fine for walks this short. The set below does the same job in linear time. The list version is O(n²) time, O(n) space.

## Remember visited squares in a set

Use the same idea, but store the squares in a set. A set answers "is this square in here?" in constant time on average, so the walk costs one check per step.

Take `NNEE`. The origin goes in the set first. The walker then lands on `(0, 1)`, `(0, 2)`, `(1, 2)` and `(2, 2)`. None of those is in the set when it is checked, so the answer is `false`. Each step is one check and one insert.

The time is O(n) and the space is O(n), because the set can hold one square per step.

Going around in a small loop is the other case. In `NESW` the walker reaches `(0, 0)` again on the last step, which is already in the set, so the answer is `true`.
