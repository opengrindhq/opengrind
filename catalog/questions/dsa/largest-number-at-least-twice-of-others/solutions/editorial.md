## Sort a copy and compare the top two

The largest value has to be at least twice each of the others. With 50 numbers, that looks like 49 comparisons.

One is enough. Doubling keeps values in order, so the biggest of the others has the biggest double. If the largest value reaches that double, it reaches all the smaller ones too.

Sorting a copy puts the two values we need at the end. The picture below does this for `[2, 9, 4, 3]`. Watch which doubles are crossed out without a check.

<figure data-figure="hardest-to-beat"></figure>

If the largest value falls short of that one double, return -1. Otherwise find the value in the original list and return its index there. Its place in the sorted copy is a different number: 3, not 1.

### Cost

Sorting takes O(n log n) time. The copy takes O(n) space.

## Track the two largest values in one pass

Sorting puts every value in order, but we read only the last two. One pass can find those two.

Keep the largest value so far with its index, and the second largest value. Each new value has three cases:

- **Larger than the largest.** It becomes the largest, and its index is saved. The old largest moves down to second.
- **Not larger than the largest, but larger than the second.** It becomes the second.
- **Neither.** Skip it.

The picture below reads the same list. Watch the orange line, drawn at twice the second value. When the list ends, the largest column must reach that line.

<figure data-figure="two-slots"></figure>

The next picture walks the second example, where it doesn't.

<figure data-figure="falls-short"></figure>

### Why nothing is lost

When a value is skipped or pushed out, the second value is at least as big. Its double is at least as high too. So a dropped value can never be the one that makes the largest fail.

The answer can't be any other number either. The largest appears once, so every other number is smaller than it. None of them can be twice as big.

Both values start at -1, below every allowed number. There are at least two numbers, so both are always filled by the end.

### The near-misses

- **Comparing with the smallest value.** On `[10, 6, 0]`, 10 is at least twice 0, so this returns index 0. But twice 6 is 12, so the answer is -1.
- **Asking for more than twice.** On `[3, 6]`, 6 is exactly twice 3. "At least twice" allows that, so the answer is index 1. A strict comparison returns -1.
- **Dropping the old largest.** On `[3, 5, 8, 11]`, every value is a new largest. If the old one isn't moved down, second stays at -1 and the code returns 3. The answer is -1.

### Cost

Each value takes at most two comparisons, so this is O(n) time. We keep two values and one index however long the list is, so it is O(1) space.
