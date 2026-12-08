## Try every first drop

Let `worst[e][f]` be the fewest drops that always settle `f` floors with `e` eggs. For the next drop, try each floor `x`. If the egg breaks, `x - 1` floors remain with `e - 1` eggs. If it survives, `f - x` floors remain with `e` eggs. Take the `x` whose worse outcome needs the fewest drops.

This is correct, and the table has `k × n` entries, each a minimum over up to `n` choices. That is O(k × n²) time and O(k × n) space. At the largest limits it is far too slow.

## Count the floors each drop covers

Track, for each egg count `j`, how many floors the drops so far can settle. Call that `covered[j]`. One more drop adds the floors settled with one fewer egg (if it breaks), the floors settled with `j` eggs (if it survives), and one more for the floor the drop tests:

`covered[j] = covered[j] + covered[j - 1] + 1`

Go through `j` from `k` down to 1, so each count still holds its old value when it is read. Keep dropping until `covered[k]` reaches `n`. The number of drops is the answer. The time is O(k × answer), and the space is O(k).

## Binary search the number of drops

After `m` drops with `k` eggs, the most floors you can settle is the sum of C(m, i) for i from 1 to `k`. Each term is the number of ways to pick which of the `m` drops break an egg. This sum grows as `m` grows, so the smallest `m` whose sum reaches `n` can be found with a binary search. Each check builds the terms one at a time, so it costs O(k), and the total is O(k × log n) time and O(1) space.

Walk through `k = 2`, `n = 10`. The floors settled after 1, 2, 3 and 4 drops are 1, 3, 6 and 10. Three drops fall short, and four reach 10, so the answer is 4.
