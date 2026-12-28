## Compare every pair

Telling whether two words are one letter apart is easy. The hard part is that we don't know which two words to put side by side.

The simplest way is to try them all. First drop the repeated words, since equal words never count. Then line up each two words and count the positions where their letters differ. If the count is ever 1, the answer is true.

The picture below runs this on example 4. The triangle has one cell for every pair, and each step fills one of them.

<figure data-figure="every-pair"></figure>

No pair is skipped, so it is correct. But 10,000 words of 20 letters make about 50 million pairs, and each takes up to 20 letter checks. For `n` words of length `L`, that is O(n² · L) time and O(n) space. One comparison settles only one pair, so we need a way to settle many at once.

## Hide one position

Look at cap and cop. They differ only in the middle. Put a star over the middle letter and both read `c*p`.

That always works. Two words that differ at one position become the same text once that position is starred. It also works backwards: if two different words share a starred text, they agree everywhere except under the star.

So we don't need to compare words. We need to notice a starred text that comes up twice. Call each starred text a key. A word of length `L` leaves `L` keys, one for each position.

After dropping repeated words, take the words one at a time. For each position:

1. Build the key: the word with a star at that position.
2. If the key was kept before, return true.
3. If not, keep it and move on.

The picture below runs this on the same list. Watch the columns. A match can only happen inside one column, because every key in it has its star in the same place.

<figure data-figure="hide-one"></figure>

The keys need fast "have I kept this?" lookups. A hash set does that: it stores values and tells you whether one is present, without scanning the rest. A key like `c*p`, whose star stands for any letter, is often called a wildcard pattern.

### Why nothing is missed

Take any two words that are one letter apart. The earlier word keeps all its keys before the later word starts. When the later word stars the position where they differ, its key is already there.

There are no false matches either. One word's own keys all differ, since each has its star in a different place. Each word appears once, so a repeated key always comes from two different words.

The star matters. The picture below runs the second example, where the answer is false.

<figure data-figure="no-repeat"></figure>

Suppose you cut the letter out and leave no star. Then ab leaves a and ba leaves a too, and the code wrongly returns true. The star keeps the position as part of the key.

Dropping repeats matters too. On `["aa", "aa"]`, the second copy would find the first copy's keys and return true. The answer is false.

### Cost

There are `n · L` keys, and building or looking up each one touches `L` letters. That is O(n · L²) time. Keeping them all takes O(n · L²) space. For 10,000 words of 20 letters, that is 200,000 keys instead of 50 million pairs.
