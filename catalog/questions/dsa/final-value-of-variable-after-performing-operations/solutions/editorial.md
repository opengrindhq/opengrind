## Add one or subtract one for each operation

The variable starts at zero, and each operation moves it by exactly one step. The only thing that matters for the total is the direction of each step. The two increments, `++X` and `X++`, both add one. The two decrements, `--X` and `X--`, both subtract one. Whether the `X` comes first or last changes nothing here, because there is no expression to read the value from.

So the method reads each operation once. If it has a plus sign, add one. Otherwise subtract one. Return the total.

Each operation is handled once, so the method takes O(n) time with O(1) space for `n` operations.

Take the first example, `operations = ["X++", "X++", "--X", "X++"]`:

| Operation | Change | X after |
|---|---|---|
| start | | 0 |
| `X++` | +1 | 1 |
| `X++` | +1 | 2 |
| `--X` | -1 | 1 |
| `X++` | +1 | 2 |

The final value is 2.

X can go below zero, as it does in the second example, and the method handles that without any special case.
