## Check one entry in each item

The rule gives a word, such as `color`, but an item is a plain list with no labels on it. So we have to know which of its three entries is the color.

The most direct way asks about the key again for every item. Is it type? Then compare the first entry. Is it color? Then compare the second. This is correct, and it is already one pass over the list. Its only waste is asking the same question once for every item and getting the same answer.

**Every item keeps its fields in the same order, so the key picks the same position in all of them.** Type is at position 0, color at 1 and name at 2. We turn the key into a position once, before the loop. After that, each item needs one comparison.

The picture below runs this on the second example, which counts the items of type grape. Watch the blue column: it is the only part of the table we read.

<figure data-figure="one-column"></figure>

With another key, only the column changes. The third example asks for a name instead.

<figure data-figure="another-key"></figure>

### Why nothing is missed

An item matches when the field named by the key equals the value, and that field is the one entry we compare. So we add 1 for every item that matches, and for no other. The loop reaches every item once, so the count at the end is exact. If nothing matches, it is still 0.

### Two near misses

It is tempting to skip the position and ask whether the value appears anywhere in the item. That breaks when the same word is one item's type and another item's color. Watch the second item below.

<figure data-figure="any-field"></figure>

It is just as easy to return at the first match, as if the question were whether a match exists. Here all three items match. The crosses mark what stopping at each step would lose.

<figure data-figure="keep-going"></figure>

Identical items are not a special case. Each one is an item of its own, so each one adds 1.

### Cost

There is one comparison for each of the n items, and a string has at most 10 letters. That is O(n) time. Asking about the key for every item would be O(n) too, so finding the position first saves only a little work. What it mainly gives is shorter code, with one comparison in the loop instead of up to three. No version can skip an item, because the last one may match.

We store the position and the count, so the extra space is O(1).
