## Count each run from nothing

Counting the colours in a run is easy. The harder part is the repaint: which ball should change, and how much can it help?

Look at one run. If two of its balls share a colour, repaint one of them in a new colour. The old colour still shows on the other ball, so the run gains exactly one. If every ball has its own colour, a repaint swaps one colour for another and gains nothing. But then the run already shows `k` colours, the most that `k` balls can.

So the code reads each run into a set. When it meets a colour the set already has, it remembers that ball as the spare one. A spare ball means one more colour.

The picture below does this on the fourth example, with `k = 4`. Watch the slots: one for each ball, blue for a colour the run has, orange for the repaint.

<figure data-figure="every-run"></figure>

Every run is measured, so the best one can't be missed. But each run reads `k` balls. That is O(n k) time and O(k) space. With 100,000 balls and `k = 40,000`, it makes about 2.4 billion reads. In the grid, most of each row was already read for the row above.

## Slide a window with colour counts

Two neighbouring runs share all but two balls. When the run moves one place, one ball joins at the right and one leaves at the left. So keep what we know about the run, and change only what those two balls change.

We also don't need to know which ball to repaint. If the run shows `distinct` colours, one repaint gives `distinct + 1`, but never more than `k`. So each run can show `min(k, distinct + 1)`.

To keep `distinct` right, use a hash map, which stores a value for each key. Here the key is a colour, and the value is how many balls in the run have it. The ball that joins adds one to its colour. The ball that leaves takes one off. When a count reaches 0, remove the entry. The number of entries is then the number of different colours.

Step through the picture below. An entry in red lost a ball, and one in green gained a ball. Compare the grid with the one before: each step reads a single ball.

<figure data-figure="moving-run"></figure>

This method is called a sliding window, here one of fixed size.

### Why it is right

The counts always describe the balls inside, because each move makes the only two changes the run goes through. An entry exists exactly while a ball of that colour is inside.

The smaller of `k` and `distinct + 1` covers both kinds of run. With fewer than `k` colours, some colour repeats, so the repaint gains one. With `k` colours, `min` stops at `k`. That also covers `k = 1`, where the answer is always 1.

### Where it goes wrong

**The entry stays at 0.** Then a colour that has left is still counted. On `[4, 7, 7, 7, 2]` with `k = 4`, the code answers 4. The last run has only the colours 7 and 2, so the answer is 3.

<figure data-figure="stale-entry"></figure>

**No limit of `k`.** Adding one to every run gives 2 for `[2, 9, 4]` with `k = 1`. A single ball can't show two colours.

### Cost

Each ball joins once and leaves at most once, and each change to the hash map takes constant time on average. That is O(n) time, whatever `k` is. The map never holds more than `k + 1` entries, so the space is O(k).
