Picture a row of plate stacks, numbered from `0` on the left. The row starts with no stacks. Every stack holds at most `capacity` plates.

Build a class `DinnerPlates` with these calls.

- `DinnerPlates(capacity)` starts the empty row.
- `push(val)` puts a plate with value `val` on the leftmost stack that has room. When every stack is full, it adds a new stack at the right end and puts the plate there.
- `pop()` takes the top plate from the rightmost stack that holds any plates, and returns its value. When there are no plates, it returns `-1`.
- `pop_at_stack(index)` takes the top plate from stack `index` and returns its value. When that stack is empty or does not exist, it returns `-1`.

An empty stack keeps its place and its number, so a later push can fill it again. Several plates may have the same value.

The picture below lists the calls of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= capacity <= 2 * 10^4`
- `1 <= val <= 2 * 10^4`
- `0 <= index <= 10^5`
- At most `2 * 10^5` calls are made to `push`, `pop` and `pop_at_stack` in total.
