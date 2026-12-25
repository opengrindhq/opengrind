## Compare each word's leading letters

Counting is the easy part. What needs care is which letters decide. The prefix may sit in the middle of a word, only its first letter may match, or the word may be too short to hold it.

Only the front of a word matters. If the prefix has `m` letters, the first `m` letters of the word settle the question, and no letter after them can change the answer.

So for each word, take its first `m` letters and compare them with the prefix. If the two are equal, add 1 to the count. This is a prefix check, and many languages have it built in: `startswith` in Python, `startsWith` in Java and JavaScript.

The picture below runs this on `["carpet", "scar", "cat", "car", "ca"]` with the prefix `car`. The prefix stays in the top row, so you can read down from it to each word's front. Watch the letters in grey: they are never compared.

<figure data-figure="front"></figure>

The two green rows are the answer, 2.

### Searching the whole word counts too much

It is tempting to ask whether the word contains the prefix. That is a different question. The picture below runs that check on `["repay", "pay", "paywall", "spay"]` with the prefix `pay`.

<figure data-figure="anywhere"></figure>

It returns 4, but only `pay` and `paywall` have the prefix at the front. The answer is 2. A match counts only when it is at position 0.

Comparing just the first letter also counts too much. With the prefix `ap`, it would let in `ant` and `alpha`.

### A word shorter than the prefix

The word `ca` has no third letter to compare with the `r` of `car`. So it can't have `car` at its front, even though both of its letters agree.

Taking the first 3 letters of `ca` gives just `ca` in Python, C++ and JavaScript, and `ca` is not equal to `car`. Java's `substring` throws an error past the end of the word, so the Java code takes at most the word's own length.

If you compare letter by letter instead, check the length first. Otherwise the loop reads past the end of the word.

### Why the count is right

Every word is checked once. It is counted exactly when its first `m` letters equal the prefix, which is the rule in the question. A word that is the prefix itself passes, because its first `m` letters are the whole word.

### Cost

There are `n` words, and each takes at most `m` letters to copy and compare. That is O(n × m) time.

The letters taken from a word need O(m) space, and one word's letters are dropped before the next. Comparing the letters in place, without the copy, brings that down to O(1).
