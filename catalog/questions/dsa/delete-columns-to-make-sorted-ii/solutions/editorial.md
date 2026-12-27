## Keep each column that breaks no tied pair

A column can look badly out of order and still be safe to keep. Another can have one letter out of place and have to go. So what makes a column bad?

The plain way is to try every set of columns and check the words that are left. With `m` columns there are 2^m sets. At 100 columns that never finishes.

A quicker idea is to judge each column on its own, and delete it if any letter comes before the one above it. The picture below runs that on the third example. Watch the second column.

<figure data-figure="each-alone"></figure>

It deletes a column for nothing. Dictionary order is decided by the first letter where two words differ. The letters after that are never looked at.

### Which pairs can still break

If every word is in order with the one below it, the whole list is in order. So we only need to watch neighbouring words.

Call two neighbours tied while they match on every column kept so far. For a tied pair, the next kept column where they differ decides their order. Once a kept column puts the upper word first, the tie is over, and no later column can change it.

So take the columns from the left, and look for a drop: a letter that comes before the one above it.

- **A tied pair drops.** Keeping the column would put those two words the wrong way round. Delete it.
- **No tied pair drops.** Keep the column. Any tied pair whose upper letter comes first is now in order for good.

The picture below runs this on the fourth example. Watch the crosses in the lower grid. They mark letters that can no longer matter.

<figure data-figure="open-pairs"></figure>

This is a greedy method: it decides each column once and never goes back.

### Why this is the fewest

Every column we delete, any valid answer must delete too.

Take the first deleted column that some valid answer keeps. Of the columns before it, that answer keeps only ones we kept. The pair that dropped for us matched on all of those, so it is tied there too. The same drop then puts it in the wrong order, so the answer wasn't valid after all.

So no valid answer deletes fewer columns than we do. And the columns we keep do leave the words in order, because no tied pair was ever allowed to drop.

### Two easy slips

**A deleted column ends no tie.** Its letters are gone, so they can't put anything in order. Take `ab`, `ba` and `aa`. The first column must go, because b drops to a. If its a before b still ended the first tie, the code would miss the drop in the second column. It would return 1, but the answer is 2.

**Equal letters end no tie either.** In `aa`, `ab` and `aa`, the first column decides nothing. The last two words are still tied when b drops to a, so the answer is 1. Words that stay tied to the end are equal, which is allowed.

### Cost

Each column is read at most twice: once to look for a drop, once to end ties. That is O(n × m) time for `n` words of length `m`, at most about 10,000 letters here. We store one flag for each pair of neighbours. The Python version also copies out one column at a time. Both are O(n) space.
