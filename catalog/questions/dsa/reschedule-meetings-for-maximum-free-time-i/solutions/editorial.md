## Add up every window of gaps

There are many ways to move a meeting, and the best place for it depends on where the others go. So stop looking at the meetings, and look at the free time between them.

With `n` meetings there are `n + 1` gaps: one before the first meeting, one between each pair of neighbours, and one after the last. A gap can be 0 long, where two meetings touch.

Now slide one meeting to the left until it touches the one before. The gap on its left closes, and the gap on its right grows by the same amount. The meeting keeps its length, so no free time is lost. One move joins two neighbouring gaps. Two neighbours moved together join three.

The picture below shows this on the fourth example, with `k = 2`. Each row moves one pair of neighbours, in orange. Watch the three gaps around the pair become one green stretch.

<figure data-figure="join"></figure>

So `k` moves join `k + 1` neighbouring gaps. A run of gaps next to each other, seen as one block, is called a window. The answer is the largest total of any window of `k + 1` gaps.

### Why no other choice does better

Take any final schedule and look at its longest free stretch. Find the nearest meeting on each side that did not move, or the edge of the event if there is none. Every meeting between those two has moved, so there are at most `k` of them.

The free time between those two fixed points is the sum of the gaps that were there at the start. That is at most `k + 1` neighbouring gaps. So no schedule beats the best window.

The gaps must be neighbours. In `best-inside-wide`, the three longest gaps add up to 49, but the answer is 44. A meeting that stays put lies between those three gaps.

### Cost

There are `n - k + 1` windows, and each one adds up `k + 1` gaps. That is O(n × k) time. With 100,000 meetings and `k = 50,000`, it is about 2.5 billion additions, which is too slow. The list of gaps takes O(n) space.

## Slide one window along the gaps

Most of that work is repeated. Two windows side by side share all their gaps but two: the first gap of the old window, and the last gap of the new one.

So keep the total. When the window moves one place, add the gap that enters and take off the gap that leaves. This method is called a sliding window, here one of fixed size.

The picture below uses the same event. The grid at the bottom has one row for each window, with its total at the end. Watch how each step reads one new gap, in green, and carries the grey ones over in the total.

<figure data-figure="slide"></figure>

The total is right at every step. It starts as the sum of the first window, and each move makes exactly the change between one window and the next. The loop runs until gap `n` has entered, so every window is compared.

Three mistakes are common:

- **Leaving out an edge.** The free time after the last meeting is a gap like any other. The gap before the first meeting is as easy to miss, and `move-everything` catches that.
- **Adding `k` gaps, not `k + 1`.** Moving one meeting already joins two gaps. In `two-meetings-k1` the answer is 4, but a window of one gap gives only 2.
- **Stopping one window early.** In `equal-gaps` the best window is the last one, because the event ends with a long gap.

The picture below shows the first mistake, on `tail-gap-trap`: a list that misses the last gap.

<figure data-figure="no-tail"></figure>

Building the gaps takes one pass, and so does sliding the window. That is O(n) time, whatever `k` is. The list of gaps takes O(n) space.
