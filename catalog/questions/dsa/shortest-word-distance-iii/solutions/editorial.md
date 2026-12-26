## Compare every pair of places

Each word may appear many times, and any two of those places could be the closest pair. When the two words are the same, one more thing can go wrong: a place must not be paired with itself.

The simplest way is to measure every pair. List the places of `word1` and the places of `word2`. Take each place from the first list with each place from the second, skip a place paired with itself, and keep the smallest gap.

The picture below does this on the third example, where both words are `moss`. Each step takes one blank cell of the grid. It measures that pair, or crosses it out when both places are the same.

<figure data-figure="every-pair"></figure>

No pair is skipped, so the answer is right. But suppose a list of 100,000 words holds only `moss`. That makes about 10 billion measurements.

If the words appear `a` and `b` times, the time is O(n + a × b). The two lists of places take O(a + b) space.

## Single pass with the latest places

### Two different words

Read the list from left to right. When you reach a `sun`, which `rain` behind it is nearest? Always the last one you passed. Every older `rain` is farther back.

So keep only two places: the latest of each word. When you reach one of the words, record its place. Then measure back to the latest place of the other word, if there is one.

The picture below walks the fourth example, with `rain` and `sun`. Watch the crosses. Each newer place crosses out the older one, with the rest of its row of pairs.

<figure data-figure="two-words"></figure>

### The same word twice

Now ask for `moss` and `moss`. Give each word its own branch, as above, and this breaks. Every `moss` takes the `word1` branch, which looks for a `word2` place. That place is never recorded, so nothing is ever measured. On `["a", "b", "a"]` it returns 3, the starting value, but the answer is 2.

The nearest partner is now the same word's previous place. So equal words get a branch of their own, with one place to remember. The order inside it matters: measure first, then record. If you record first, the place is measured against itself and the gap is 0.

In the picture below, each new `moss` is measured to the one just before it. Then the older one is crossed out.

<figure data-figure="same-word"></figure>

The first and last `moss` are never measured together. The one between them is closer to both.

### Why nothing is missed

Take any pair. One of its two places comes later in the list. When the pass reaches that later place, it measures the nearest partner behind it. If the pair used an older partner, its gap is bigger, so it can't be the answer.

This needs a measurement at both words. If you measure only on reaching `word2`, a `word1` that comes just after a `word2` is lost. The test `middle-pair` catches it: the answer comes out as 5 instead of 1.

### Cost

Each word is read once and compared with two words of at most 10 letters. So the time is O(n). The pass keeps two places and the best gap, however long the list is, so the space is O(1).
