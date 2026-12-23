## Check every substring

What's hard here: a string has a huge number of pieces, and you don't know which one is longest. The direct answer is to try them all.

Take every start and every end. Count the different characters in between. Keep the longest piece that has at most `k`.

The picture below does this on the first example, with `k = 2`. The grid has a cell for every piece: its row is the start, its column the end. Each step checks one row.

<figure data-figure="pieces"></figure>

No piece is skipped, so the answer is right. But there are about n²/2 pieces, and counting the characters of one takes up to n steps. That is O(n³) time. Each piece is copied before it is counted, so it is O(n) space. With 100,000 characters there are about 5 billion pieces, which is far too slow.

Look at the red cells. In each row, once a piece fails, every longer one fails too. We counted them all for nothing.

## Slide a window and keep letter counts

The insight: adding characters never fixes a piece that has too many different ones. So a start that has failed once is finished, and we never go back to it.

Keep a window, the piece from `left` to `right`. Also keep `counts`, a map from each character in the window to how many copies it holds. The number of entries is the number of different characters.

1. Move `right` one place and count its character.
2. While `counts` has more than `k` entries, lower the count of the character at `left` and move `left` on. Remove an entry when its count reaches 0.
3. The window fits again, so compare its length with the best.

This technique is called a sliding window.

In the picture below, each step settles a whole column of the grid: every piece with the same end. Watch `c` arrive. Dropping one `a` is not enough, because the window still holds another. Only when the last `a` goes does the window fit.

<figure data-figure="window"></figure>

### Why nothing is missed

`left` stops at the first start that fits. Every earlier start holds too many different characters, so it is crossed out. Every later start gives a shorter piece, in grey. So the window is the longest piece that fits for each end, and the longest of those is the answer.

### The trap: a zero left in the counts

A character whose count is 0 has left the window, but its entry still adds one to the size of the map. The picture below runs that mistake on `s = "abcbbbcd"` with `k = 2`.

<figure data-figure="stale"></figure>

The window never recovers. The code returns 2, but the answer is 6.

Another slip is to start a new window at the character that breaks the old one. On `s = "xyzzyxq"` with `k = 2` that returns 3. The answer is 4, `yzzy`, and its first `y` sits before the `z` that broke the window. So drop only what you must.

### Cost

There is a loop inside a loop, but `left` only moves forward. Each character joins the window once and leaves it at most once. That is O(n) time. The map never holds more than `k + 1` entries, so it is O(k) space.
