## Scan all the words again for each word

Counting the words is easy once the substring is cut into them. Knowing which ones repeat is harder: the second copy of a word can be far from the first.

Cutting comes first. Take the text from `start` up to the character before `end`, and split it at its spaces. Several spaces together are one cut, so they never make an empty word.

Now take each word in turn and compare it with the whole list. If it is there more than once, it is a repeat. Add it to `repeated` unless it is already listed.

The picture below does this on the fourth example. Each step fills one row of the grid, a comparison with every word. Watch the later rows: they count words that were counted before.

<figure data-figure="compare-all"></figure>

This is correct, because every word is compared with every other. But 6 words take 36 comparisons, and 30,000 words take 900 million. For a text of `n` characters that is O(n²) time in the worst case. The list of words takes O(n) space.

## Count words with a map

Most of that grid is wasted. When we meet a word again, we compare it with the whole list once more, although we already passed its earlier copies.

So remember them. Keep a table with one count for each different word. Reading a word adds one to its count, and equal words always reach the same entry. A table that finds an entry by its key, here the word, is called a map.

The picture below runs this on the same example. Watch the table: the grid needed a row of comparisons for each word, and here each word changes one count.

<figure data-figure="count-once"></figure>

The counts already hold the answer. A word belongs in the list when its count is above one. Each word has one entry, so it is listed once.

The entries are in the order the words were met, not in alphabetical order. So sort the words that were kept, then put the number of words in front.

<figure data-figure="keep-repeats"></figure>

The C++ and Java code reads the range one character at a time. It treats the position at `end` as a space, which closes the last word. Its map keeps the words in alphabetical order, so there is nothing to sort at the end.

### Why it's correct

Every word in the range is read once and adds one to its own entry. So after the pass, each count is exactly how often that word appears. A count above one is the question's own rule for a repeated word.

### Where it goes wrong

The mistakes are mostly at the edges of the range. The character at `end` is outside it. The picture below takes that character by mistake, on the text `ab ab cd` from 0 to 4.

<figure data-figure="one-too-many"></figure>

One extra letter turned `a` into `ab` and invented a repeat. Splitting the whole text before applying the range fails too: the substring `ab a` ends in the word `a`, which is only part of a word in the text.

### Cost

Cutting and counting read each character a fixed number of times, which is O(n). Keeping the words in order costs up to O(n log n), so that is the total time. The words and their counts take O(n) space.
