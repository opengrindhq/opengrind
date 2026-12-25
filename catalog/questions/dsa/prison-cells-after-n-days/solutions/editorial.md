## Simulate every day

One day is easy: look at each cell's two neighbours. The hard part is `n`, which can be a billion.

Start with one day. Every cell must read yesterday's row, so the new day gets a row of its own. Its two ends stay empty. Each cell between them becomes occupied when its old neighbours match.

The picture below works out the only day of the second example, one cell at a time. The two blue cells are the ones being compared.

<figure data-figure="one-day"></figure>

Two empty neighbours count as a match, just like two occupied ones. It's easy to forget that case.

Writing into the same row is the other trap. The next cell would then read a value from today. That mistake already fails on the first example.

Do this `n` times and the answer is right. For eight cells a day is a fixed amount of work, so this is O(n) time and O(1) space. A billion days need about 6 billion comparisons, which is far too slow.

## Skip the repeating loop

After day one the two end cells are always empty. Only six cells can still vary, so at most 2⁶ = 64 different rows can appear. With more days than rows, some row must come back.

A row that comes back tells us the future. The next row depends only on the current one, so the same row is followed by the same days again. The rows go round in a loop.

So keep a record of each row and the day it first appeared. The code uses a hash map, which finds a row in one step. Each day, look the row up before working out the next one.

The picture below starts from a full row and wants day 25. Watch the last line.

<figure data-figure="remember"></figure>

Day 8 has the row of day 1, so the loop is 8 − 1 = 7 days long. Going round it once more changes nothing. From day 8 there are 17 days left, and 17 is two loops of 7 and 3 more days.

The next picture puts one loop on each line, so days in the same column have the same row. Only three more days are worked out.

<figure data-figure="skip"></figure>

Day 11 and day 25 are two whole loops apart, so they share a row. Finding a repeat and jumping over whole loops is called cycle detection.

### Where the shortcut goes wrong

**The first row may stand outside the loop.** In the record of rows, day 0 has occupied ends, so it never comes back. That is why we count the days left from the repeated day, not from the start. The hidden test `fourteen-days` catches code that walks `n % 14` days from the start: it walks none and returns the input.

**The loop isn't always 7 days.** Many rows need 14. The hidden test `eight-days-edge` fails when the code assumes 7. Measuring the loop from the record avoids guessing.

### A shorter version

Running all 256 possible starts shows that every row from day one on is in a loop of 1, 7 or 14 days. All three divide 14. So you can work out day one, then `(n - 1) % 14` more days, with no record at all. It holds only for eight cells, and in an interview you would have to say how you checked it.

### Cost

From day one to day 65 there are 65 rows but only 64 possible ones, so a repeat comes by day 65. In fact it comes by day 15. After it, fewer than one loop is left to walk.

Neither number depends on `n`, so for eight cells this is O(1) time. The record holds at most 65 rows, so it is O(1) space too.
