## Read the whole range every day

Picks may repeat, so one day's choice never limits another. The best total is each day's largest cost, added up. The hard part is finding those largest costs without reading the same restaurants again and again.

The simplest way does read them again. For each day, look at all `window` restaurants in its range and keep the largest cost.

The picture below does this on the fourth example, with 5 days and a window of 3. Each row is a day, and each column is a restaurant. Watch the grey cells: the day before has just read them.

<figure data-figure="every-day"></figure>

It is correct, because every range is read in full. But 100,000 days with a window of 100,000 make 10 billion reads. That is O(days × window) time and O(1) extra space. We need to carry something from one day to the next.

## Monotonic deque of positions

Remembering only the largest cost is not enough. When that restaurant drops out of range, we need the next best, and we have forgotten it. So which restaurants are worth remembering?

**When a new restaurant costs at least as much as an older one, the older one can never be a better pick again.** The older one leaves the range first. So every day left that can visit the old one can visit the new one too.

Drop those beaten restaurants as soon as they are beaten. The ones still waiting then go down in cost, from oldest to newest. The oldest, at the front, is always the largest cost. When it leaves the range, the next in line is ready.

We add and drop at the back, and let the front go. A list open at both ends is a deque. One kept in falling order is a monotonic deque. It holds positions, not costs, so we can tell when the front is out of range.

The picture below runs it on the same grid. Look at the orange column when a restaurant arrives: it covers every row the beaten one had left. Those cells are crossed out, and no day ever reads them.

<figure data-figure="waiting-line"></figure>

### Why nothing is missed

A restaurant is dropped for one of two reasons. It is out of range, or a newer one costs at least as much. Neither kind is needed again, so each day's largest cost is always still waiting. It is at the front, because everyone behind it costs less.

The front must be checked every day. The picture below skips that check, on costs `[5, 1, 1, 1]` with a window of 2.

<figure data-figure="stale-front"></figure>

The 1s never beat the 5, so nothing else would remove it. The right total is 5 + 1 + 1 = 7.

Start adding only when the first range is full. On the first example, adding from the very first restaurant counts an extra 4 and gives 20 instead of 16.

The total can reach 100,000 × 10⁹, or 10¹⁴. That needs a 64-bit integer.

### Cost

Let `n` be the number of restaurants, `days + window - 1`. One arrival may drop many others. But each restaurant joins once and leaves at most once, so all the drops together are at most `n`. That is O(n) time, however wide the window.

The deque holds only restaurants still in range, at most `window` of them. With a wide window that can be most of the line, so it takes O(n) space.
