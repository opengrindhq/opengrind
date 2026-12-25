## Check every substring

What's hard here: a long word has billions of substrings, and each one has to pass two tests, on its vowels and on its consonants.

The direct way tries every start. Grow the substring one letter at a time, and keep the set of vowels seen and the number of consonants. Add one whenever all five vowels are there with exactly `k` consonants. Once there are more than `k`, stop: every longer substring holds those consonants too.

The picture below does this on `aeiouxa` with `k = 0`. The grid has a cell for every substring: its row is the start, its column the end. Each step settles one row.

<figure data-figure="every-start"></figure>

No substring that could count is skipped, so the answer is right. But the stop may never come. In 200,000 letters that are all vowels, about 20 billion substrings are checked, one by one. That is O(n²) time. The set holds at most five vowels, so the space is O(1).

To be fast, we must count many substrings in one step.

## Count many substrings at each step

"Exactly `k` consonants" is awkward: a longer substring can stop working. "At least `need` consonants" is easy. A substring that has all five vowels and enough consonants keeps them when it grows. So once a start works for one end, it works for every later end.

Keep a window from `left` to `right`. For each letter that joins at `right`:

1. Update the count of each vowel and of the consonants.
2. While the window has all five vowels and at least `need` consonants, drop the letter at `left` and move `left` on.
3. Add `left` to the total. Every start before `left` works for this end, and there are `left` of them.

This is a **sliding window**. It counts too much, though: substrings with more than `k` consonants are in the total as well. So we run it again with `need = k + 1`, and subtract:

**exactly k = (at least k) − (at least k + 1)**

The picture below makes both passes over one grid. A step is one move of `left`. It settles a start for this end and all later ends, which is the rest of that row. The code adds the same cells one column at a time.

<figure data-figure="two-passes"></figure>

The first pass counts 4 and the second 3, so the answer is 1: `aeiou`.

### Why nothing is missed

`left` stops when the window lacks a vowel or has too few consonants. A later start holds even fewer letters, so it can't work for this end either. A start that `left` has passed worked once, so it still works. The starts before `left` are therefore exactly the ones that work.

Everything the second pass counts was also counted by the first. So subtracting removes exactly the substrings with more than `k` consonants. Stopping after the first pass is the usual slip: it returns 4 on `aeiouxa`.

`left` can move several places at one end. In `oaeixuqqeaiou` with `need = 1`, the last `o` moves it from 1 to 6. If a vowel never appears, `left` stays at 0 and the answer is 0.

### The trap: adding one for each end

It is tempting to keep one window with at most `k` consonants, and add one whenever it has what we want. The picture below runs that on `aeiou` written three times, with `k = 0`.

<figure data-figure="one-per-end"></figure>

The code returns 11, but the answer is 66. It counts one start for each end. But 1 start works for the first end that counts, 2 for the next, and so on up to 11.

### Cost

In each pass a letter joins the window once and leaves at most once. Two passes are still O(n) time. Five vowel counts and a few numbers take O(1) space. The total can reach about 20 billion, so C++ and Java need a 64-bit integer.
