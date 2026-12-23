## Give each station to the longest piece

The new stations can go anywhere, even between whole numbers. So there is no list of places to try.

The widest gap sets the answer, so the first station must go there. Most people put it in the middle, then halve the next widest gap, and so on. The picture below does that with the fourth example, where `k` is 5. Watch the gap of 27.

<figure data-figure="halving"></figure>

Halving gives 6.75, but the answer is 5.4. The four stations in the gap of 27 are badly spaced. No station has a fixed place until the end, so those four can spread out evenly.

So don't halve a piece. Keep each gap cut into equal pieces, and give each new station to the gap whose pieces are longest. Then divide that whole gap again, by one more piece. The picture below does this on the same gaps.

<figure data-figure="cut-again"></figure>

This misses nothing. While the longest piece stays, so does the largest distance, and only a station in its gap can shorten it.

Finding the longest piece reads all `n` gaps, once for each of `k` stations. That is O(n × k) time and O(n) space. With 5,000 stations and `k` at 100,000, it is 500 million reads, which is too slow.

## Binary search on the largest gap

Placing stations one by one is what makes that slow. So turn the question round. Pick a length `d`, and ask how many stations it takes to make every distance at most `d`.

One gap answers that alone. A gap of length `g` needs `ceil(g / d)` pieces, where `ceil` rounds up. It takes one station fewer than that to make the cuts. The picture below tries `d` = 6 on three of the gaps.

<figure data-figure="one-guess"></figure>

Add up the stations over all the gaps. If the total is at most `k`, the length `d` can be done.

A longer `d` never needs more stations. So the lengths split once: too short on the left, long enough on the right. The answer is where they meet, and one try settles a whole side of it.

Start with `low` at 0 and `high` at the length of the whole line. Try the middle, `mid`.

- If `mid` can be done, so can every longer length. Move `high` down to `mid`.
- If it can't, neither can any shorter length. Move `low` up to `mid`.

The picture below runs the first eight rounds. Grey marks the lengths ruled out. Watch the range left close in on 5.4.

<figure data-figure="close-in"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### When to stop

Lengths can be fractions, so `low` and `high` never have to meet. Stop when the range is too narrow to matter. After eight rounds `high` is 5.5, which is still 0.1 too big.

The line is at most a billion long. About 50 halvings bring that under one millionth. The code always runs 100 rounds, which is more than enough and needs no stopping test.

### Why nothing is missed

`high` always holds a length that can be done. Everything at or below `low` can't be. So the answer stays between them in every round, and `high` ends within the allowed error of it.

### A trap

Count stations, not pieces. A gap that already fits is one piece and needs no station. In `one-station-widest`, the gap of 30 is cut once, and the answer is 15. Counting pieces charges one station to every short gap as well, so 15 looks impossible.

### Cost

Each round reads the `n` gaps once, and there are 100 rounds. That is O(n × 100) time, whatever `k` is. Only a few numbers are kept, so space is O(1).
