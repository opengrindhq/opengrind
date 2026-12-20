## Try every start position

You can change letters, but only `k` of them, and you don't know which piece of the string to spend them on.

First, the cost of one piece. Say it fits if at most `k` changes make it one letter. The changes should go to every letter but the most common one. So a piece of `size` letters whose most common letter fills `top` places needs `size − top` changes.

The plain way tries every start. From each start, add one letter at a time, keep a count for each letter, and stop once the piece needs more than `k` changes. Adding a letter raises `size` by one and `top` by at most one, so the changes never go down. Every longer piece from that start fails too.

The picture below runs this on the first example, `AABCBBB` with `k = 1`. The grid has a cell for every piece: its row is the start, its column the end. Watch row 0: `AABC` needs two changes, so it turns red, and every longer piece from 0 is crossed out without a count.

<figure data-figure="every-start"></figure>

Each start can run to the end of the string, so the time is O(n²). On 100,000 letters with a large budget, that is about five billion steps. The space is O(1): 26 counts.

The waste shows in the last rows. The walk from 2 already counted every letter after it. The walks from 3, 4, 5 and 6 count them again, and none comes out longer.

## One window that moves along the string

Only the length is asked for. And a piece that fits still fits with a letter cut off its end. So a fitting piece that ends at a new letter is at most one letter longer than the best that ended before it. Each new letter needs one test: the best so far, plus that letter.

Keep a window from `left` to `right`, as long as the best fit found so far. Add the letter at `right`. If the window now needs at most `k` changes, it grows by one. If not, drop the letter at `left` and move `left` one step. The window slides and keeps its length. It never shrinks. This is a sliding window.

In the picture below, each step settles one column of the same grid: every piece that ends at the new letter. Green is the one piece tested, when it fits; red, when it doesn't. Longer pieces are crossed out, shorter ones grey. Watch column 3: `AABC` fails, so the window slides to `ABC`. `ABC` needs two changes itself. That is fine: the window only holds the best length, 3.

<figure data-figure="window"></figure>

### Why `top` may be out of date

`top` is the most places one letter has filled in the window so far. It never goes down, even after that letter leaves.

The window first slides when it needs `k + 1` changes, and is then exactly `top + k` long. After that, it can grow only if `size − top` stays within `k`, which needs a letter to fill more than `top` places. That count is real, so the window only ever grows on a real fit. An old `top` can't make it grow; it only means a slide, which keeps the length. So the final window is as long as the best fit, and the answer is its length, `n − left`.

### The traps

Taking `top` from the letter just added fails on `BAAAB` with `k = 2`. The last `B` fills two places, so the window seems to need three changes. But the three `A`s need only two, and the whole string fits: the answer is 5.

Forgetting to lower the count of the letter that leaves fails on `ABA` with `k = 0`. Its old count says two `A`s, so the window grows to 2. The answer is 1.

### The cost

`right` visits each letter once, and `left` moves at most `n` times. The time is O(n). The space is O(1): 26 counts, whatever the length of the string.
