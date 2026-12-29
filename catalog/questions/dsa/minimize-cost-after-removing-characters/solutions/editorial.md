## Remove from the largest group each time

Removing any character lowers the cost, but not every character lowers it by the same amount. We have only `m` removals, so we want each one to save as much as it can.

Positions don't matter here. The cost depends only on how many of each letter are left, so 26 counts describe the whole string.

The direct way is to try every split of the `m` removals between the letters. With 26 letters, there are far too many splits. We need to know what one removal is worth.

### What one removal saves

Say a letter appears `c` times. Its cost is `c × c`, a square of dots with `c` rows and `c` columns. The picture below takes the third example, `s = "qqq"` with `m = 5`, and removes one letter at a time.

<figure data-figure="peel"></figure>

One removal strips the outer row and the outer column. Each has `c` dots and they share a corner, so the cost falls by `2c - 1`. As the square shrinks, each removal saves less.

So the letter with the most copies left always offers the largest saving.

### Taking the largest saving

Now write out every saving on offer, one column for each letter. The picture below does this for the fourth example, `s = "abacabacb"` with `m = 4`. Watch the blue number move from column to column as the counts change.

<figure data-figure="savings"></figure>

Each step needs the largest count, and then puts back a count one smaller. A **max-heap** does exactly this: it hands over its largest number without searching the rest. When a count reaches 0, it isn't put back. If the heap runs empty, we stop early.

The heap holds counts, not letters. Two letters with the same count save the same amount, so it doesn't matter which one we remove.

### Why it's correct

Any `m` removals take `m` numbers from that grid, and no `m` numbers can add up to more than the `m` largest. So the `m` largest are the most we could hope to save.

We can always reach that. Savings fall going down a column, so the largest number left in the grid is always at the top of some column, free to take. A method like this, which takes the best choice now and never goes back on it, is called greedy.

### Where it goes wrong

**Staying with one letter.** The largest count can change after every removal. The picture below shows a version that sorts the counts once and drains the first letter, on `s = "aaabbb"` with `m = 3`.

<figure data-figure="drained"></figure>

**A 32-bit cost.** A string of 100,000 equal letters costs 10,000,000,000 before any removal. Keep the cost in a 64-bit integer.

### Cost

Counting the letters takes O(n) time. The heap never holds more than 26 counts, so each removal takes O(log 26), a small fixed amount. The total is O(n + m log 26) time. The JavaScript version reads all 26 counts for each removal instead, which is also a fixed amount.

The counts and the heap hold at most 26 numbers each, so the space is O(1).
