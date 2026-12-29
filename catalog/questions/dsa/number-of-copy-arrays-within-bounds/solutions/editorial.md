## Try each first value

A copy has up to 100,000 entries, and each has its own pair. It looks as if there are many choices to make. How many are there really?

Only one. The steps are fixed by the original, so once the first entry is picked, every other entry follows. The whole copy moves as one piece. Start it one higher, and every entry is one higher.

So the simplest way is to try every value the first pair allows. Build the copy from each one, and count those whose entries all stay inside their pairs.

The picture below does this on the third example. Blue cells are the values each pair allows. Watch the green shape: it keeps its form and slides one place right at each step.

<figure data-figure="slide-copy"></figure>

This is correct, because every copy has some first entry and we try them all. But the first pair can hold a billion values, and each may need all `n` entries checked. That is O(n × (high₀ − low₀ + 1)) time, where `low₀` and `high₀` are the ends of the first pair. It uses O(1) space.

Look at the last row when the run ends. The values that work sit together in one block, 4 to 6. If we can find the two ends of that block, we don't need to try anything.

## Shift each pair, then intersect

Each entry is the first entry plus a fixed amount, its **shift**: `original[i] - original[0]`. In the third example entry 1 is always 2 more than the first entry.

That turns a limit on any entry into a limit on the first one. If entry 1 must be 4 to 10, the first entry must be 2 to 8. We take the shift off both ends of the pair.

After that, every pair talks about the same number. The first entry must lie in all the moved ranges at once, so we keep only the part they share. This is called intersecting the ranges. The highest low end becomes `low`, and the lowest high end becomes `high`.

The picture below runs this on the same example. At each step, compare the purple bar in the two grids: it has the same length, moved by the shift. Then watch the last row lose values from its ends.

<figure data-figure="move-pairs"></figure>

The last row ends exactly as it did before, with 4 to 6 in green. This time four steps found it, one for each entry after the first. The number of values tried no longer matters.

### Counting what is left

Both ends are allowed, so `low` to `high` holds `high - low + 1` values. Each is the first entry of exactly one copy.

Sometimes the ranges share nothing. The picture below runs the fourth example, where the last pair needs a first entry of 3 and the first pair stops at 2.

<figure data-figure="none-left"></figure>

Here `high - low + 1` happens to be 0. With a wider gap it goes negative: `original = [1, 2]` with pairs `[5, 5]` and `[1, 1]` gives -4. So we return `max(0, high - low + 1)`.

### Why it's correct

A first entry inside every moved range puts each entry inside its own pair, because adding the shift back undoes the move. A first entry outside some moved range puts that entry outside its pair. So the shared values are exactly the first entries that work.

The shift is measured from the first entry, not from the entry just before. Taking off only the last step finds 2 copies in the third example, not 3.

### Cost

Each entry takes one subtraction and two comparisons, so this is O(n) time. Only `low` and `high` are kept, so it is O(1) space. How wide the pairs are makes no difference.
