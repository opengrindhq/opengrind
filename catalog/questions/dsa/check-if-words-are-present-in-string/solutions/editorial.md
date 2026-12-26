## Search for each word on its own

A word can hide anywhere in the text, even in the middle of a longer word. So a quick look at the words between the spaces isn't enough.

No word's answer depends on another word's. So we can take them one at a time and ask one question: where could this word begin? Call each such position a start.

At a start, lay the word on the text and compare letter by letter. If all the letters agree, the word is there, and we stop. If one differs, move on to the next start. When no start is left, the answer is false.

The word has to fit. A word of `m` letters in a text of `n` characters fits only at starts 0 to `n - m`.

The picture below runs this on the first example. Watch the crosses and the grey boxes: a word gets `false` only when they cover the whole text.

<figure data-figure="each-word"></figure>

### Why nothing is missed

If the word is in the text, it begins at some position, and all of it fits from there. That position is one of our starts, so we either try it or stop earlier at another match. And we answer true only after every letter has agreed, so a true is never wrong.

A common slip is to stop one start early. That misses `ld` at the end of `Hello big world`.

### When the word is longer than the text

Then no start fits. The loop runs zero times, and the answer stays false. In the picture below, that is the middle word.

<figure data-figure="no-room"></figure>

### Case matters

It is tempting to lower-case both sides before comparing. The picture below runs that check on the text `Stop Stop`.

<figure data-figure="lower-case"></figure>

Lower-casing throws away the difference the question asks about. Compare the letters as they are given.

### Spaces don't mark words

Another tempting check splits the text at its spaces and looks for an equal piece. The picture below runs it on `Mixed CASE words here`.

<figure data-figure="pieces-only"></figure>

A space is only one more character of the text. The words have none, so a match never runs across one, as `bc` shows: it is not in `a b c`.

### Cost

Let `k` be the number of words. Each word has at most `n` starts, and each start compares at most `m` letters. That is O(k × n × m) time.

At the limits that is 1,000 words, 1,000 characters and 10 letters: about 10 million letter comparisons. It runs well inside the time limit, so this simplest method is all we need. Stopping at the first match saves some work, but a word that is absent still costs all its starts.

Beyond the answer list, we keep only the current start and whether the word was found. The Python and JavaScript code also copies out the letters it compares, at most 10 at a time. That is O(1) extra space.

Most languages have this search built in, such as `word in s` in Python. It gives the same answers.
