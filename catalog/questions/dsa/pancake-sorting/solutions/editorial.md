## Search every arrangement

One flip moves many plates at once. A flip that helps one plate can spoil the place of another, so it's hard to say which flip is good.

The simple way is to try them all. Think of every order of the plates as a point, and every flip as a line to another order. Now we want a path from the start to the order we need.

Take the orders one flip away, then those two flips away, and so on. This is breadth-first search. For each new order, remember which order it came from and the flip that made it. When the right order turns up, follow those notes back to the start and read off the flips.

The picture below runs it on three plates, `[1, 3, 2]`.

<figure data-figure="every-order"></figure>

It finds the fewest flips, because nearer orders are always met first. But n plates have n! orders (1 × 2 × 3 and so on, up to n). Three plates have 6, ten have over 3 million, and we may get 100 plates.

Each order tries up to n flips, and each flip copies n plates. That is O(n! × n²) time and O(n! × n) space. It only suits a handful of plates.

## Place the largest plate with at most two flips

We don't need the fewest flips. The limit is `10 * n`, which leaves room for a simple plan: settle one plate at a time, and never disturb it again.

Which plate first? Every flip moves the top plate, so the top is never a safe place. But a flip of the top `k` plates leaves everything below them alone. So the bottom is safe, and the largest plate belongs there.

How does a plate reach the bottom? Only the top plate can land there, when we turn over the whole stack. So first bring the largest plate to the top, by turning over every plate down to it. Then turn over the stack.

Now the largest plate is settled. Forget it and do the same with the plates above it.

The picture below runs this on `[3, 1, 5, 2, 4, 6]`. Watch the green plates grow from the bottom up. Some plates need both flips, some are already on top and need one, and some need none.

<figure data-figure="largest-first"></figure>

This method is called pancake sort.

### Why it works

Say `size` plates are not settled yet. They are the numbers 1 to `size`, on top of the settled ones. The largest of them, `size`, belongs at the bottom of this group.

Both flips turn over at most `size` plates, so no settled plate moves. After them, one more plate is settled. When only plate 1 is left, it is on top, where it belongs.

### Traps

- **The flip is one more than the index.** A plate at index `i` has `i` plates above it, so turn over `i + 1`. With `i`, the plate stays where it is. On `[1, 3, 2]` the stack ends as `[3, 2, 1]`.
- **On top is not settled.** Index 0 only saves the first flip. On `[3, 2, 1]`, skipping plate 3 returns no flips at all.
- **Turn over only the unsettled plates.** The second flip is `size`, not `n`. A flip of all `n` pulls the settled plates off the bottom, and `[4, 1, 3, 2]` comes out wrong.

### Cost

Each plate from `n` down to 2 needs at most two flips, so there are fewer than `2 * n` flips. That is well inside the limit.

For each plate, we look through the stack once and turn over at most `n` plates twice. That makes O(n²) time. The working copies of the stack and the list of flips take O(n) space.

The list isn't always the shortest. In the picture it has 6 flips, and the search above would find 5.
