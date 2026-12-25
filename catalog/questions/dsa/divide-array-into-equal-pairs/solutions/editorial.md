## Sort, then check neighbours

Every element needs a partner with the same value, but that partner may sit anywhere in the list.

The direct way is to take each element and scan the rest for an equal one that isn't used yet. With 1,000 elements that can take about 250,000 comparisons, because every element may scan a long way. That is O(n²) time.

The scan is slow because equal values are far apart. So bring them together: sort a copy of the list. Equal values now sit side by side, and partners can be read off two boxes at a time.

The picture below does this for `[5, 6, 5, 6]`. Watch the bracket: it compares two boxes, then moves on by two.

<figure data-figure="sorted-pairs"></figure>

### Why one mismatch settles it

The next picture has three copies of each value. Watch what happens at the third 8.

<figure data-figure="no-partner-left"></figure>

Everything before the bracket is already in equal pairs. Everything after its first box is a bigger value. So that first box holds a copy with no partner, and we can return `false` at once. It doesn't matter which copies we paired earlier, because equal copies are interchangeable.

### Cost

Sorting takes O(n log n) time, and reading the copy takes O(n). The sorted copy takes O(n) space.

## Toggle each value in a set

The sort does more than we need. We never use the order of the values, only whether each copy finds a partner. So read the list once and remember the values that are still waiting for one.

A value that isn't waiting joins the set. A value that is waiting has just found its partner, so it leaves. Switching in and out like this is called toggling. Each lookup in a hash set takes constant time on average.

In the code, the set is `odd`. Watch it grow and shrink below.

<figure data-figure="waiting-set"></figure>

### Why it never misses

Two copies of one value never wait together, because the second pairs with the first. So a value is in the set exactly when we have seen an odd number of its copies.

If the set ends empty, every copy found a partner. If a value is left, all its other copies are already paired, and no other value can help. No split exists.

<figure data-figure="left-waiting"></figure>

### Mistakes that look right

- **Pairing the list as it stands.** For `[5, 6, 5, 6]` this compares 5 with 6 and returns `false`. The answer is `true`.
- **Asking only for two copies of each value.** `[5, 5, 5, 6, 6, 6]` passes that check, but the third 5 and the third 6 have no partner.
- **Checking that the set's size is even.** For `[9, 9, 9, 8, 8, 8]` two values are left, and two is even. The set must be empty.

### Cost

One pass with one lookup per element is O(n) time on average. The set holds each different value at most once, so it takes O(n) space. Here values stop at 500, so it never holds more than 500.
