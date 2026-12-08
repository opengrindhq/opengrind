## Scan for the largest on every pop

Keep the waiting values in a plain list. A push appends to the list. A pop looks through the whole list for the largest value, reports it, and removes it. A pop on an empty list reports -1.

This is correct and easy to write. The cost is the scan: each pop is O(n) time, so n operations can take O(n^2) time in the worst case. Space is O(n).

## Binary max-heap in an array

Store the values in an array that works as a binary tree, where every parent is at least as large as its children. The largest value is always at index 0.

A push appends the value at the end, then swaps it upward while it is bigger than its parent. That takes at most one swap per level, so O(log n) time.

A pop reports index 0. It then takes the last value, puts it at the root, and swaps it downward with its larger child while a child is bigger. Again one swap per level, so O(log n) time. Space is O(n).

On example 1, `kinds = [1, 1, 1, 2, 1, 2, 2]` and `values = [4, 7, 1, 0, 9, 0, 0]`:

The three pushes give the array [7, 4, 1]. The first pop reports 7 and moves the last value, 1, to the root: [4, 1]. Push 9 climbs to the root: [9, 1, 4]. The next pop reports 9, leaving [4, 1]. The last pop reports 4. The output is 7, 9, 4.
