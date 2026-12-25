## Keep the record as a stack

Numbers are easy to record. The hard entry is `C`, because it changes what "the most recent score" means for every entry after it.

One way is to keep every score in a list and only mark the deleted ones. Then `C`, `D` and `+` must walk back past the marked scores to find one that still counts. After 300 deletes in a row, that is a walk past 300 scores, and the next `C` walks past them all again. With `n` entries this can take O(n²) time.

But a deleted score is never needed again. If we remove it from the list, the scores that remain stay in order, and the most recent one is always at the end.

So every entry works at that end:

- A number goes on the end.
- `D` reads the last score and adds its double.
- `+` reads the last two scores and adds their sum.
- `C` removes the last score.

A list where you add and take only at one end is called a stack, and that end is its top. After the last entry, add up what the stack holds.

The picture below runs this on the third example. Watch 10: it is covered by -4, and `C` makes it the top score again, just in time for `D`.

<figure data-figure="record"></figure>

### Why it is correct

After each entry, the stack holds exactly the scores on the record, oldest at the bottom. A new score is the most recent, so it belongs on top. A `C` deletes the most recent score, so it takes the top one. What lies below is the record as it was before that score was added. So the top one or two scores are always the ones `D` and `+` ask for.

### Two slips with a running total

You can also keep a running total while you go. Then `C` has two jobs: take the score off the stack, and take it off the total.

**The score stays in the list.** The picture below runs that mistake on `6 2 C D +`. The total is right after `C`, so the slip is easy to miss. Watch the crossed-out 2: `D` and `+` both read it.

<figure data-figure="left-behind"></figure>

**The score stays in the total.** Code that deletes the score but never takes it off a running total returns 7 on `7 C`. The record is empty, so the answer is 0. Adding up the stack once at the end avoids this.

### Cost

Each entry reads or changes at most three scores at the top, and the final sum visits each remaining score once. So this is O(n) time. If no entry is a `C`, the stack holds one score for each entry: O(n) space.
