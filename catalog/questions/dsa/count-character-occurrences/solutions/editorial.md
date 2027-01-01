## Start over after each match

One match is easy to find: read from the left until you see `c`. The question is what to do after that, because more matches may follow.

A first idea is to repeat the same search. Find a match, count it, mark it as counted, and go back to the start. The next round skips every marked match and stops at a new one. When a round reads the whole string and finds nothing new, we are done.

The picture below runs this on `degree` with `c = e`. Each row is one round. Blue letters were read, and the green one is the new match.

<figure data-figure="restart"></figure>

The answer is right. Each round counts one new match, and the marks stop it being counted again.

But look at how much is blue or green: 19 reads for a string of 6 letters. The early letters are read in every round, and they tell us nothing new.

There is one round for each match, plus a last one that finds nothing. Each round can read all `n` letters. In the worst case every letter matches, so this is O(n²) time. For 100,000 equal letters that is about 5 billion reads. The marks take one entry per letter, so O(n) space.

## Count matches in one pass

After a match, nothing behind it can change. Every letter to its left was already checked. So don't go back: step to the next letter and keep the count.

Read `s` once from the left. If the letter equals `c`, add one to `count`. If not, leave `count` alone. At the end, return `count`.

In the picture below, watch the row of counts under the letters. It goes up under each green letter and stays the same under each grey one.

<figure data-figure="one-pass"></figure>

The two `e`s at the end sit side by side, and each adds one. A letter's neighbours don't matter, only whether it equals `c`.

### Why it's correct

After each step, `count` is the number of matches among the letters read so far. It starts at 0, when nothing has been read. Each letter then adds one if it matches and nothing if it doesn't. After the last letter, "read so far" is the whole string.

That last letter is where a small slip hurts. A loop that stops at `i < n - 1` never reads it. On `s = zzzq` with `c = q` that loop returns 0, but the answer is 1. Looping over the letters themselves, as the Python, C++ and JavaScript code does, leaves no end position to get wrong.

### Cost

Each letter is read once, with one comparison, so this is O(n) time. We can't read fewer: a letter we skip could be a match. Only one number is stored, so it is O(1) space.
