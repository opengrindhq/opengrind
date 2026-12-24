## Try every order

The hard part is that no sticker is sure to be a good first pick. A natural rule is to take the sticker that covers the most missing letters. The picture below follows that rule on `aabb`, with the stickers `aa` and `ba`. Watch what the first pick leaves behind.

<figure data-figure="greedy"></figure>

So we have to try more than one sticker. But we don't have to try them all. Look at the first letter still missing. Some sticker in any answer must supply it, and the order stickers are used in doesn't matter. So we can say that sticker comes first, and try only the stickers that have the letter.

Cut one of them, and the same question remains for fewer letters. The answer is one sticker plus the fewest for the letters left. We keep the smallest over the stickers tried.

Step through the picture, which spells `banana` with `bat` and `tan`. A crossed-out sticker lacks the first missing letter, so it is skipped. Each step brings one answer back up the tree, to the purple box, or to a blue one when only `n` is missing. The blue boxes all ask about the same letter.

<figure data-figure="tries"></figure>

If no sticker has the letter, those letters can't be covered. The answer there is `-1`, and the picture below shows it passing up.

<figure data-figure="stuck"></figure>

This is correct, because every sticker that could supply the first letter is tried. It is also slow. In the tree for `banana`, `n` was left three times, and each time it was solved from scratch.

With `S` stickers and `L` target letters, each cut covers at least one letter. So the search is at most `L` cuts deep, with up to `S` choices at each. One cut reads the letters left and 26 letter counts. That is O(S^L · (L + 26)) time. Space is O(S + L²): the letter counts of each sticker, and the letters left at each level of the recursion.

## Remember each leftover

The answer depends only on which letters are missing, not on which stickers were cut before. So solve each set of missing letters once, and keep its answer. This is recursion with memoization, a form of dynamic programming.

The letters left are written in sorted order. That way the same letters always give the same key, whatever order the stickers came in.

Step through the same example. The row below the tree gains a box for each answer. Watch for the orange boxes in the tree, where `n` comes back.

<figure data-figure="memo"></figure>

Here it saves two small calls. On a long target it can save almost all of them.

Two mistakes break this:

- **Missing the `-1` case.** With `ab` and `cd` for `abe`, nothing covers the `e`. Adding one to a `-1` gives 0, as if no stickers were needed.
- **Keeping only the successes.** Impossible letters come back too, so keep their `-1` as well. Otherwise the search is still slow when the target can't be spelled.

### Cost

Each target letter is either covered or still missing, so there are at most 2^L sets of missing letters. For 15 letters that is 32,768, and fewer when letters repeat. Each set tries up to `S` stickers, and one cut reads the letters left and 26 counts. That is O(2^L · S · (L + 26)) time.

Space is O(S + 2^L · L): each sticker's letter counts, and a key of up to `L` letters for every answer kept.
