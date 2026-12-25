## Walk forward from every pair

We don't know which values to keep. The longest chain may start anywhere, and it may leave out values along the way.

But two values settle a lot. Once the first two values of a chain are chosen, the third must be their sum. Then the fourth is fixed too, and so on.

So take every pair of values as the start of a chain. Look forward for the sum. If it is there, take it and look for the next sum. Stop when a sum is missing, and keep the longest chain of three or more.

The picture below does this on the second example, `[3, 4, 7, 11, 15]`. The blue values are the starting pair, and the green ones are taken by the walk. The grid keeps the length found from each pair.

<figure data-figure="every-pair"></figure>

It is correct, because every chain starts with some pair, and a pair can only grow into one chain.

Now look at the pair 4, 7. Its walk finds 11, but the longer chain from 3, 4 had already passed through all three. We keep walking the ends of chains we have seen.

A list of 1000 values has about 500,000 pairs, and each walk can look through the rest of the list. That is O(n³) time, which is too slow, and O(1) space.

## Longest chain ending in each pair

Look at a chain from its end instead. The last two values fix the one before them: it is the last value minus the one before last. The picture below shows this for a chain ending with 7, 11.

<figure data-figure="look-back"></figure>

So a pair can only extend one earlier pair. If we already know how long that chain is, the new one is one longer.

Keep a box for every pair, holding the length of the chain that ends with it. For positions `i < j`, compute `need = arr[j] - arr[i]` and find its position `k`. A hash map from each value to its position finds it at once.

- If `k` is before `i`, the box gets `length[k][i] + 1`.
- Otherwise no chain is extended. The box says 2, for the pair alone.

In the picture below, purple is the pair, blue is the box it reads, and green is the longest chain. Watch the arrows: 3, 4 leads to 4, 7, which leads to 7, 11. The length grows from 2 to 3 to 4 with no walking.

<figure data-figure="chain-ends"></figure>

Filling small answers and building on them like this is called dynamic programming.

### Why nothing is missed

Take any chain of three or more, and look at its last two values. The code reaches that pair and computes the one value that can come before it. The box for the earlier pair is already final, because its last value is `arr[i]`, and we fill the boxes for `arr[i]` before those for `arr[j]`.

Two checks are easy to forget:

- **The needed value must come earlier.** On `[1, 2, 4]`, the pair 2, 4 needs another 2. The list has only one, and the pair is already using it. Without the check `k < i`, the code returns 3 instead of 0.
- **A pair alone is not an answer.** On `[2, 5, 11]` every box says 2, and the answer is 0.

### Cost

Each pair takes one subtraction and one lookup, so this is O(n²) time. The grid has a box for every pair of positions, so it is O(n²) space: a million boxes for 1000 values.
