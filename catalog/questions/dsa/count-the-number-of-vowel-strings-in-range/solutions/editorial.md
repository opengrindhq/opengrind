## Check every word in the range

Nothing here is hard to compute. What needs care is reading the rule exactly: which letters decide, and which words are in the range.

### The plain way

The first idea is to take each word from `left` to `right` and read all its letters. Then we ask whether the word fits the rule. That gives the right count, but most of the reading is wasted. A word of 10 letters costs 10 reads.

### What decides a word

The rule names two letters: the one a word starts with and the one it ends with. It says nothing about the letters between them. So those letters can't change the answer, and we never need to read them.

That leaves two reads per word, however long the word is. With words of at most 10 letters the saving is small, but it would matter for very long words.

The picture below runs this on `["sky", "ewe", "ioa", "tree", "owl"]`, with `left = 1` and `right = 3`. Watch the grey letters: they are never read.

<figure data-figure="walk"></figure>

A word with one letter needs no special case. `a` starts with `a` and ends with `a`, so both tests read the same letter.

### Testing only the start

It is easy to test how a word starts and forget how it ends. The picture below runs that check on `["ab", "ec", "ii", "ux"]`, with all four words in the range.

<figure data-figure="start-only"></figure>

Testing only the end goes wrong the same way. On `["ba", "cb", "ad", "ui"]` it counts `ba`, which starts with a consonant. It returns 2, and the right answer is 1.

### Stopping before `right`

The range includes the word at `right`. In many languages a loop leaves out its end value unless you ask for it: Python's `range(left, right)` stops one word early. The picture below shows this on `["ae", "ea", "ti", "ou"]`, with `right = 3`.

<figure data-figure="stops-short"></figure>

The fix is `range(left, right + 1)`, or `i <= right` in the other three languages.

### Why the count is right

The loop visits every position from `left` to `right` once, and no other position. So no word in the range is missed, and no word outside it is counted. At each position we add 1 exactly when the word starts and ends with a vowel, which is the rule itself.

When no word fits, nothing is ever added, and the answer is 0.

### Cost

Let `n` be the number of words in the range. Each word takes two reads and two vowel tests, so the time is O(n). We can't do better for one range: a word we skip might be a vowel string.

We keep one counter and two letters at a time, so the extra space is O(1).
