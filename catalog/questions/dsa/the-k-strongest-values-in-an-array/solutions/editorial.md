## Measure and rank every value

Strength is not size. A small value can be stronger than a large one, because only the distance from the centre counts. So nothing can be compared until we know the centre.

The centre is a position in sorted order, so sort a copy of the list first. The centre is the value at position `(n - 1) // 2`.

Now the rule can be followed as it is written. Measure every value's distance from the centre. Rank the values, farthest first, with the bigger value first on a tie. Keep the first `k`.

The picture below does this on `[16, 5, 10, 17, 1, 11, 15, 8]` with `k = 4`. Watch the shape the columns make.

<figure data-figure="measure-all"></figure>

This is correct, because it compares every value by the exact rule. Two sorts take O(n log n) time. The distances and the ranking take O(n) space.

But the second sort does more than we need. It orders all `n` values, and we return only `k` of them. The columns hint at a shortcut: they fall to the centre, then rise. The first sort had already put the strongest values at the ends.

## Sort, then take from both ends

In sorted order, moving away from the centre never brings a value closer to it. So on each side, the farthest value is the one at the end. The strongest value overall must be one of the two ends.

That means one comparison finds it. Measure the left end and the right end, and take the one that is farther away. What is left is still sorted, so the same reasoning holds again. Repeat until `k` values are taken. Moving inward from both ends like this is called two pointers.

The picture below runs it on the same list. The orange line is the centre, and the two blue bars are the distances being compared. The longer bar wins.

<figure data-figure="walk-in"></figure>

Four comparisons were enough. The values 8, 10 and 11 were never measured.

### Why nothing is missed

Take any value between the two ends. If it is at or below the centre, the left end is at least as far away. If it is at or above the centre, the right end is. So no value inside can be farther than both ends.

On a tie, the right end is the one to take. It comes later in sorted order, so it is never the smaller of the two. That is why the code tests `high_gap >= low_gap`, with the equals sign.

Two slips give wrong answers here:

- **Losing the tie.** With `>` in place of `>=`, a tie goes to the smaller value. On `[3, 9, 5, 1, 7]` with `k = 1`, the centre is 5, and both 1 and 9 are 4 away. The answer is 9, but this version returns 1.
- **The wrong middle.** Position `n // 2` is the upper middle when `n` is even. On `[1, 2, 3, 4]` with `k = 2`, it makes the centre 3 and returns 1 and 4. The centre is 2, and the answer is 4 and 3.

### Cost

Sorting takes O(n log n) time. The walk adds `k` steps of constant work, so the sort decides the total. The sorted copy takes O(n) space, and the answer holds `k` values.

Both approaches have the same O(n log n) bound. This one sorts once instead of twice, and stores no distances.
