## Scan s once for each word

One word is easy to check. The hard part is 5,000 words against a string of 50,000 letters.

Start with one word. Read `s` from the front and remember which letter the word needs next. When that letter turns up, take it and move on to the word's next letter. Pass over any other letter, since it is one we delete.

Taking the first match is always safe. A later copy of the same letter would leave less of `s` for the rest of the word.

The picture below checks the three words of the fourth example this way. Watch the grid: every word fills a whole row.

<figure data-figure="every-letter"></figure>

A word counts when all its letters were taken. A word that can be made this way is called a subsequence of `s`.

This is correct, but `s` is read again for every word. That is O(W · |s|) time for `W` words, up to 250 million reads here. Stopping when a word is complete doesn't fix it, because a word that fails still reads to the end. The space is O(1).

## Search each letter's positions

Most of those reads passed over letters the word didn't need. If we knew where each letter stands, we could go straight to the next one.

So read `s` once and write down the indices of each letter. They come out in order. For each letter of a word, look in that letter's list for the first index after the last one used. The list is in order, so a binary search finds it.

In the picture below, a crossed-out index is too early to use. Watch the second word, which needs the same letter twice.

<figure data-figure="jump"></figure>

The search must look strictly after the last index used. Allow the same index, and one letter of `s` can match two letters of a word. With `s = "abc"`, the word `aa` would then count, though `s` has only one `a`.

A letter that isn't in `s` has an empty list, so its search fails at once.

Building the lists takes O(|s|) time and space. If the words have `L` letters in total, the searches take O(L · log |s|) time.

## Bucket the words by the letter they wait for

The first approach read `s` once for each word. Turn it round: read `s` once, and move all the words together.

At any moment, an unfinished word waits for exactly one letter. When `s` shows another letter, that word can't move, so we needn't look at it. Keep one bucket for each letter, holding the words that wait for it.

Now read `s`. For each letter, empty its bucket and let every word from it take the letter. A word with no letters left is counted. Any other word goes into the bucket of the letter it needs next.

In the picture below, orange marks the letter each word waits for. Watch the second letter of `s`, where no word is looked at.

<figure data-figure="waiting"></figure>

### Why nothing is missed

Each word still takes the first match for each of its letters, exactly as in the first approach. It sits in the bucket of the letter it needs, so it can't miss one. A word still in a bucket at the end ran out of `s`.

Empty the bucket before moving its words. A word such as `aa` goes back into the bucket it came from. If we were still walking that bucket, it would take the same letter of `s` twice. On `s = "abc"` that mistake counts `aa`.

### Cost

Each letter of `s` is read once. Each letter of each word turns green at most once in the picture, and that is one move. So the time is O(|s| + L): at most 50,000 reads and 250,000 moves.

A word is in at most one bucket at a time, as its row number and how many letters it has taken. That is O(W) space.
