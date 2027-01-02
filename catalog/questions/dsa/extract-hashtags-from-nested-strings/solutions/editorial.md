## Cut each string into words

Finding a hash sign is easy. But most hash signs here don't start a hashtag: the one in `a#b`, a `#` on its own, the two in `##e`. We need a test that tells them apart.

The rule asks for a hash sign that is first in the string or comes right after a space. Cut the string at its spaces, and that is always the first character of a word. So we only need the start of each word. It is a hashtag when its first character is `#` and its second is a letter or a digit.

One hashtag is enough to keep the whole string. So stop at the first one and go on to the next string.

The picture below runs this on the fourth example, one word at a time. Watch the two words of `a#b #c`: the first has a hash sign inside it, and the second starts with one.

<figure data-figure="cut-words"></figure>

Check that a word has two characters before you read the second one. A lone `#` has only one, as example 2 shows.

With `n` characters in all the strings together, this takes O(n) time: every character is copied once and looked at once. The words of one string are kept while we read them, so the extra space is the length of the longest string.

That is fast enough. But it copies every string, piece by piece, only to read two characters of each word.

## Scan each string once

We don't need the words. The cut only told us what stood right before the hash sign, and we can look there directly.

So whether a hash sign starts a hashtag depends on its two neighbours and nothing else. Walk along the string. At each `#`, check both sides:

- **Before it:** a space, or nothing because the `#` is the first character.
- **After it:** a letter or a digit.

If both sides pass, keep the string and stop reading it. If not, keep walking, because a later hash sign may pass.

The picture below checks the same strings. Each step jumps to the next hash sign and looks at the cells on its two sides.

<figure data-figure="two-sides"></figure>

The ends of the string need care, because a side may be missing. The code treats a missing side as a space. Before the first character, a space passes, as it should. After the last one, a space is not a letter or digit, so it fails, as it should.

### Why it is correct

The two checks are the definition of a hashtag. We stop only after finding one, so a kept string always holds a hashtag. We drop a string only after all its hash signs have failed, so no hashtag is missed.

The order comes free: we read the strings in order and add each kept one to the end.

A common mistake is to check only the first hash sign of each string. In `tag#one #two` the first one fails and the second one starts a hashtag. The test `mid-word-hash` catches this. Another is to add the string again at each hashtag. In example 1, `wow #Coding #2024` has two and must come back once.

### Cost

Each character is looked at a fixed number of times, so this takes O(n) time. Nothing is copied while checking. Beyond the answer, we store one position and two characters, so the extra space is O(1).
