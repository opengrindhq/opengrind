## Walk inward over the pairs

The mirror rule is the hard part. It ties the first house to the last, so a colour picked at one end matters again at the far end.

The plain way is to try every colouring and keep the cheapest one that obeys the rules. With three colours for each house, that is 3ⁿ colourings: about 3.5 billion for a row of only 20 houses.

### Why left to right fails

Without the mirror rule, we could walk along the row. For each house, we would keep three totals: the least cost so far if this house gets colour 1, 2 or 3. The next house builds on a total in another colour.

The picture below does that on four houses. The first and last cost 1 in colour 1 and 9 otherwise. Watch what the last step forgets.

<figure data-figure="left-to-right"></figure>

The totals gave 4, but the answer is 12. A total remembers the last colour only. To obey the mirror rule, it would have to remember the colours of the whole first half. Those choices double with every house, so that is far too slow.

### Fold the row

Houses `i` and `n - 1 - i` must differ. So handle them together, as one pair. The picture below folds the row, so that each pair stands one above the other.

<figure data-figure="fold"></figure>

After the fold, every rule sits inside one pair or between a pair and the next. So walk inward from the two ends, a pair at a time. The next pair needs to know only the colours of the pair just painted.

### Six totals for each pair

A pair takes two different colours, so there are only six ways to colour it. For each way, keep the least total so far.

To work out a new total, choose the colours of houses `i` and `j`. Add their two costs. Then add the least total of the pair outside them, leaving out any that repeat a colour next door. House `i` is compared with house `i - 1`, and house `j` with house `j + 1`.

The next picture uses four houses, the third example, so you can watch each total. A heading of 2 & 3 means colour 2 on the left house and colour 3 on the right.

<figure data-figure="one-pair"></figure>

The smallest total above, 6, is crossed out half the time. It is the cheapest start, but not every pair can follow it.

A longer row repeats that step for each pair. Here is the second example, with a whole pair at each step.

<figure data-figure="inward"></figure>

### Why nothing is missed

Take the best painting and look at the pairs painted so far, ending in some way to colour the newest pair. They must cost the least possible for that ending. If a cheaper start had the same ending, we could swap it in, and the pairs further in would never notice.

So six totals hold all that the rest of the row needs. Building each answer from smaller finished answers like this is called dynamic programming.

Two shortcuts break it:

- **Keeping only the cheapest way for each pair.** On the second example that gives 18, but the answer is 16. The cheapest outer pair forces the next pair into dearer colours.
- **Checking one side only.** If only the left houses are compared, the second example gives 12. Two neighbours on the right share a colour.

### Cost

There are `n / 2` pairs. Each has six totals, and each total looks at the six before it. That is a fixed amount of work for a pair, so the time is O(n). Only the last six totals are kept, so the space is O(1).

The total can reach 100,000 × 100,000, or 10 billion. That is too big for a 32-bit integer, so use a 64-bit one.
