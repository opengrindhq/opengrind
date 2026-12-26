## Check every piece

Copies of a piece may overlap, so one stretch of a repeated letter can hide several of them. We don't know which piece wins.

The simplest way is to try every piece of the string. Skip a piece that mixes letters, or one already counted. For each new one, go through the string and count every place it starts. Each place is one copy.

The picture below runs this on the first example. A row of the grid is a length, and a column is a start. Watch the list at the bottom: a piece turns green when it has at least three copies.

<figure data-figure="every-piece"></figure>

This is correct, because every piece is looked at. A string of `n` letters has about n²/2 pieces, and checking one reads up to `n` letters. That is O(n³) time. The pieces already counted can hold about n²/2 letters in all, so it takes O(n²) space.

With at most 50 letters there are only 1,275 pieces, so this is fast enough here. But it searches the whole string again for every new piece.

## Work out the counts in one pass

Look at one stretch of equal letters, such as `aaaaa`. Where can a copy of `aa` start? On every letter except the last one, so there are four copies. Make the piece one letter longer and one more place is lost.

So a stretch of `r` equal letters holds `r - k + 1` copies of its piece of length `k`. A small sum replaces the search.

Now read the string once and cut it into stretches, each as long as it can be. Keep a row of counts for each letter, with one count for each length. Every stretch adds its copies to its letter's row.

In the picture below, each step works out one length in one stretch. Watch the counts for b: the second stretch adds to what the first one left.

<figure data-figure="add-up"></figure>

At the end, go through each letter's row from the longest length down, and stop at the first count of at least 3. The largest length found is the answer. If no count reaches 3, as in `aab`, it is -1.

### Why nothing is missed

A one-letter piece can't contain a change of letter, so each copy sits inside exactly one stretch. The sum counts every copy there, and adding the stretches of a letter gives its total.

Two slips give a wrong count:

- **Leaving out copies that overlap.** The picture below divides the stretch by the length instead. On `aaaaa` it returns 1, but the answer is 3.
- **Counting only whole stretches.** On `aaa` that finds one copy of `aaa` and returns -1. But `a` has three copies inside it, so the answer is 1.

<figure data-figure="no-sharing"></figure>

### Cost

The stretches together have `n` letters, so finding them and adding their copies takes O(n) time. There are at most 26 rows of `n + 1` counts to fill and read, so the whole pass is O(n) time and O(n) space. At 50 letters you won't feel the difference. At a million you would.
