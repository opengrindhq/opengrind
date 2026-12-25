## Try orders until one fits

Each letter only compares two neighbours, so a number that suits one letter can leave nothing that suits the next.

The simplest way is to write the numbers `0` to `n` in every order. Check each order against the letters, and return the first that breaks none.

The picture below runs this on `DD`, the fourth example. The grid has a row for each order. Watch how many rows are crossed out before one fits.

<figure data-figure="every-order"></figure>

It is correct, because no order is skipped before one fits. But `n + 1` numbers have `(n + 1)!` orders. Ten letters already give about 40 million. Each check reads up to `n` letters, so this is O((n + 1)! · n) time. It keeps one order at a time, which is O(n) space.

We need to pick each number so that we never have to undo it.

## Take the smallest or largest free number

Call a number free while it is not in the list yet. At the start, `0` to `n` are all free.

Say the first letter is I. The number after this one must be higher, but we don't know which number that will be. So place the smallest free number, `0`. Every number left is higher, so the I holds whatever comes next.

A D is the mirror image. Place the largest free number, and every number left is lower.

**Each choice settles its letter for good, before the next number is chosen.** The numbers left always run from `lo` to `hi` with no gaps, because we only take from the two ends. So two variables are enough to know what is free.

The picture below runs this on `IDDI`, the first example. The blue block is where the rest of the list can still go. For an I it lies wholly above the new point, and for a D wholly below it.

<figure data-figure="low-or-high"></figure>

Taking from the two ends of a range like this is called two pointers. It is also a greedy method: it takes a choice that is safe now and never goes back.

### Why it's correct

Look at any letter. The number placed for it is lower than everything still free if the letter is I, and higher if it is D. The next entry comes from those free numbers, so the letter holds. That is true for every letter, and no number is used twice.

There are `n` letters and `n + 1` numbers. When the letters run out, `lo` and `hi` meet on the one number left. It must still be added at the end. Forget it, and the letter `I` alone returns `[0]` instead of `[0, 1]`.

A tempting shortcut for a D is `n` minus the count of numbers placed so far. That count includes the numbers an I took from the low end. On `ID` the shortcut places 0, then 2 − 1 = 1, and then 1 again. The D should take `hi`, which is still 2.

### Cost

Each letter places one number with constant work, so this is O(n) time. The list returned holds `n + 1` numbers, which is O(n) space. Beyond it, only `lo` and `hi` are kept.
