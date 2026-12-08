## Undo one move at a time

Each move has only one possible undo. If `tx > ty`, the last move must have added `ty` to `tx`, so the point before it was `(tx - ty, ty)`. If `ty > tx`, it is symmetric. If `tx == ty` there is nothing to undo, because the point would have to come from a zero coordinate.

Keep undoing until the point equals the start, or a coordinate falls below its start. This is correct, but each undo takes away only the smaller coordinate once. With values near 10⁹, a gap like `(1, 2)` to `(10⁹, 2)` takes about 5 × 10⁸ steps. Time is O(tx + ty) in the worst case, and space is O(1).

## Undo many moves with a remainder

Repeated subtraction of the same smaller number is one remainder. So when `tx > ty`, replace `tx` with `tx % ty` in one step, and do the same with `ty` otherwise. Stop when a coordinate reaches its start, or when they become equal.

Then check the leftover case. If `tx` equals its start, the other coordinate can only grow by steps of `tx`, so `(ty - sy)` must be a whole multiple of `tx`.

Example `(2, 3)` to `(5, 8)`: from `(5, 8)`, `8 % 5 = 3` gives `(5, 3)`. Now `y` equals its start `3`, so check `(5 - 2) % 3 = 0`. The answer is `true`.

Every two steps at least halve the larger value, so time is O(log max(tx, ty)) and space is O(1).
