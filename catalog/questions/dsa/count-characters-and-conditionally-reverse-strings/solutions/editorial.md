## Search chars for every letter

Reversing a word is one line. The count is where this goes wrong, because letters can repeat in two places. A repeat in the word counts every time. A repeat in `chars` counts for nothing.

The direct way is to take each letter of a word and search `chars` from the start. If the letter is there, add one and stop searching. Stopping matters: it is what keeps a letter listed twice from adding two.

The picture below runs this on the second example, where `chars` lists z twice. Watch the top row: a letter that isn't there costs a try of every box.

<figure data-figure="search-chars"></figure>

The answer is right, but the same three boxes are searched again for every letter. That took 20 comparisons for 8 letters. With L letters in all the words and C entries in `chars`, the time is O(L × C). The result takes O(L) space.

Here `chars` has at most 26 entries, so this still passes. The repeated search is the part to remove.

## Count with a set, reverse odd counts

For each letter we only need a yes or a no: is it in `chars`? Where it is, or how often it is listed, doesn't matter.

A hash set answers exactly that question. It keeps each letter once and finds it in about one step, however many it holds. So build the set from `chars` once, before the first word. Then each letter of each word costs one lookup.

Here is the second example again. The set holds only two letters, because the second z added nothing.

<figure data-figure="ask-the-set"></figure>

Eight letters took eight lookups, and the counts are the same as before.

### From the count to the result

Once a word is counted, only even or odd matters. The next picture takes the first example one word at a time. Watch kiwi: its count is zero, and zero is even, so it stays.

<figure data-figure="by-word"></figure>

`count % 2 == 1` is the test for odd. The count must start again at zero for each word.

### Why it's correct

Each position of a word is looked at once, and adds one exactly when its letter is in the set. That is the count the question asks for.

Two shortcuts break it:

- **Adding up each entry of `chars`.** For the word abc with `chars` a and a, that counts a twice. The count becomes 2, so abc is kept instead of becoming cba.
- **Counting different letters.** The word three with `chars` o and e has two e's, so its count is 2 and it stays. Counting e once gives 1, and the word is wrongly reversed.

### Cost

Building the set takes C steps, and each letter takes one lookup on average. Reversing a word reads its letters once more. So the time is O(L + C).

The result takes O(L) space, and the set takes O(C), at most 26 letters.
