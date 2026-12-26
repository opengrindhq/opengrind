## Recount the list for every value

Many orders of moves are possible, and an early move can leave a copy that can never go. Where do we start?

A move only takes equal values, so different values never affect each other. Take one value, count its copies, find the fewest moves for that count, and add up the results.

The simplest way to count is to read the whole list again for each value. The picture below does it on the first example. Watch the grey boxes: each step reads all of them for nothing.

<figure data-figure="recount"></figure>

### The fewest moves for one count

A move takes at most three copies. So a count needs at least a third of itself, rounded up, in moves. Any count of two or more can meet that number. Take triples and look at what is left over:

- **Nothing left:** triples alone do it. Six copies take 2 moves.
- **Two copies left:** they are one pair. Five copies take 2 moves.
- **One copy left:** no move takes a single copy. Put it with one triple, and those four copies make two pairs. Seven copies are a triple and two pairs, 3 moves.

A value with one copy has no triple to give up. It can never go, so the whole answer is `-1`.

### Cost

With `n` entries and `d` different values, this takes O(n · d) time. If 100,000 entries are all in pairs, that is 50,000 values and 5 billion reads. The set of values takes O(n) space.

## Sort, then count runs

Reading everything again is the waste. Sort a copy of the list, and equal values stand side by side in a run. Then one walk measures every run, and a run's length is that value's count.

Watch the arrow in the second example: the count is known when it reaches a different value.

<figure data-figure="runs"></figure>

The last run has no different value after it. The walk goes one place past the end to close it.

On the third example, the sorted copy is `[11, 12, 12]`. The run of 11s is one long, so the walk stops at once and returns `-1`.

### Cost

Sorting takes O(n log n) time and the walk takes O(n). The sorted copy takes O(n) space.

## Count each value once

The order never mattered, only the counts. A hash map is a table that finds a value's entry in one step on average. It gets every count in one pass, with no sort.

The picture below turns each count into moves. On the left, a value's copies are packed three to a row. That is the most any move could take, so the rows used are the fewest moves possible. On the right are the real moves. Watch the orange copy: it changes row, and the number of rows stays the same.

<figure data-figure="thirds"></figure>

In code, `(count + 2) / 3` in whole-number division rounds up. Adding 2 pushes any leftover into one more move and leaves an exact third unchanged.

### The traps

- **One move for each copy left over.** Two copies left over are one pair, so one move. On `[7, 7]` this shortcut returns 2, not 1.
- **Pairs first.** On `[3, 3, 3]`, a pair and a single copy count as 2 moves. One triple does it in 1.
- **Missing the single copy.** On `[7, 8]`, rounding up gives 2 moves, but neither value can go. Check for a count of one before rounding.

The picture below runs the first of these, one move for each copy left over, on the first example.

<figure data-figure="one-each"></figure>

### Cost

One pass counts and one pass reads the table: O(n) time on average. The table has one entry for each different value, so it takes O(n) space at most.
