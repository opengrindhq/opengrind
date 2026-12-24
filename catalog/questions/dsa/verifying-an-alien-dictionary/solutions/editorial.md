## Compare every pair of words

Comparing two words is easy in the alphabet we know. Here the letters come in a different order, so `<` on the raw words gives the wrong answer.

Numbers fix that. Swap each letter for its place in `order`, counting from 0. Now a smaller number means an earlier letter, so two words compare as two lists of numbers. The first numbers that differ decide. If one list ends before that, it goes first.

A list is sorted when no word belongs before a word above it. So the simplest check takes every word and compares it with every word after it. The picture below does this on the fourth example. The grid has a cell for every pair, and each step fills one row.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. For `n` words of up to `L` letters it takes O(n² · L) time, and O(n · L) space for the numbers. With 100 words that is 4,950 pairs. Most of them tell us nothing new.

## Compare neighbours with a position table

Start with one pair of words. We need the place of a letter many times, so work out all 26 places once. A small table, `position`, maps each letter to its place. One lookup then gives the place of any letter.

The picture below reads the first example letter by letter. Grey letters match and decide nothing. Watch where the reading of each pair stops.

<figure data-figure="first-difference"></figure>

Now, which pairs need checking? Suppose `rat` goes before `rate`, and `rate` goes before `race`. Then `rat` goes before `race`, and we never have to compare them. So it is enough to check each word against the one right after it.

The picture below runs this on the same four words as before. Blue cells are pairs we check. Crossed cells are pairs that are settled without a check. Crossed letters are never read either: the first difference already decided the pair.

<figure data-figure="neighbours"></figure>

The first pair, `rat` and `rate`, had no letters that differ. The shorter word was first there, which is right. The picture below shows the other way round.

<figure data-figure="word-runs-out"></figure>

### Why it is correct

If any neighbouring pair is the wrong way round, the list is not sorted. If every neighbouring pair is right, each word goes before the next, or equals it. Following that down the list, every word goes before all the words below it, or equals them. So the whole list is sorted.

Three near misses are worth testing:

- **Forgetting that a word can end.** Then `["lemon", "lem"]` passes, though `lem` should come first.
- **Reading on after the first difference.** In `["cz", "da"]`, `c` before `d` settles it. The later `z` and `a` don't count.
- **Rejecting equal words.** `["same", "same"]` is sorted. Only a longer first word is wrong when no letter differs.

### Cost

Each word is read at most twice, once with the word above it and once with the word below. So the time is O(n · L), plus 26 steps to fill the table. The table always holds 26 numbers, so the extra space is O(1).
