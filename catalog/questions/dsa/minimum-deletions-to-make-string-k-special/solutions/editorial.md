## Try each count as the lowest kept

A gap that is too wide can be closed from either side. We can trim the common letters, or delete a rare letter completely. The best answer often does both, and it isn't clear where to stop.

### Fix the lowest count first

Only the number of copies of each letter matters, so count them. Positions in the string play no part.

Trying every mix of deletions is far too slow. But suppose someone tells us `low`, the lowest count we keep. Then no kept letter may have more than `low + k` copies. Call that limit `cap`. Each letter now has one cheapest choice:

- Fewer than `low` copies: deletions can't add copies, so the whole letter goes. The cost is its count.
- More than `cap` copies: trim it down to `cap`. The cost is `count - cap`.
- Anything in between stays as it is, at no cost.

Add up the costs, and that is the price of this `low`. The only question left is which values of `low` to try.

### Only real counts need trying

The picture below prices a `low` that no letter has, then raises it to the next count that some letter does have. Watch the crossed-out squares.

<figure data-figure="raise-lowest"></figure>

No letter lies between the two values, so the same rows are deleted. The limit moves up, so the longer rows are trimmed less. Raising `low` to a real count never costs more. So we only try counts that letters already have, and there are at most 26 of them.

### Price every candidate

The picture below runs this on the fourth example. In each step the green columns are the counts allowed. Every crossed-out square is a deletion.

<figure data-figure="try-each"></figure>

A small `low` saves the rare letters and trims a lot. A large one trims little and deletes whole letters. The cheapest is in between here, at `low = 5` with 4 deletions.

### Why it's correct

Some plan is cheapest, and it has a lowest kept count, or it deletes everything. We have just seen that the lowest count can be raised to a real one at no extra cost. For each real count, the code finds the cheapest plan. Deleting everything costs the full length, which is where `best` starts. So nothing cheaper is missed.

### The tempting shortcut

It is tempting to keep every letter and trim down to the rarest one. The picture below runs that idea on seven a's and one b, with `k = 0`.

<figure data-figure="keep-all"></figure>

It pays 6 deletions to save one b. Deleting the b costs 1.

### Cost

Counting takes one pass over the string. Then each of at most 26 counts is checked against at most 26 counts, which is a fixed amount of work. So the time is O(n), for a string of `n` characters. The counts take 26 slots at most, so the space is O(1).
