Build a stack-like structure with two operations.

- `push(val)` puts the integer `val` on top.
- `pop()` removes and returns the value that appears most often in the structure, counting every copy. If several values are tied for most often, it picks the one with a copy nearest the top. Whichever value is picked, the copy nearest the top is the one removed.

Implement a class `FreqStack`. Its constructor takes no arguments. It has the methods `push` and `pop`, as described above.

## Constraints

- `0 <= val <= 10^9`
- At most `2 * 10^4` calls will be made to `push` and `pop` in total.
- `pop` is only called when the structure holds at least one value.
