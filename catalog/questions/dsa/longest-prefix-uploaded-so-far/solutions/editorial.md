## Scan from video 1 on every call

Videos arrive in any order, and most of them don't change the answer. Video 5 can be up for a long time before it counts, because it has to wait for videos 1 to 4.

The simplest way is to keep a set of the videos that are up. On each `longest` call, check video 1, then video 2, and so on. Stop at the first one that is missing, or at the end.

The picture below walks the first example, one call per step. Watch the green cells: every `longest` call starts again from video 1.

<figure data-figure="scan-again"></figure>

It is correct, but it repeats itself. One call can check all n videos, so `longest` costs O(n) time. An upload is O(1), and the set takes O(n) space. With 100,000 videos uploaded in order and a call after every second one, that is about 2.5 billion checks.

## Mark each video and advance a counter

**No upload is ever taken back, so a video that has been counted stays counted.** The answer can only grow, and we never need to check those videos again.

So keep the last answer in a counter, `prefix`. Mark each upload in an array, at the position of its number. On a `longest` call, look at the video just after `prefix`. While it is up, move `prefix` onto it. Then return `prefix`.

The picture below makes the same calls. A crossed cell is a check the scan made and this version skips.

<figure data-figure="carry-on"></figure>

The third `longest` call makes a single check. Video 5 is up, but video 3 is missing, so nothing after it matters yet.

One upload can let a whole run in. In the second example, videos 3 and 2 arrive before video 1. The next picture opens up the last `longest` call, one pass of its loop per step.

<figure data-figure="one-call"></figure>

### Why it's correct

Videos 1 to `prefix` are always up. When the loop stops, the next video is missing or there are no more videos. So the run can't be longer than `prefix`, and it can't be shorter.

A tempting shortcut is to remember only the largest video uploaded. On `max-is-not-prefix`, video 4 is the only one up. The shortcut answers 4, but the run is 0.

<figure data-figure="largest"></figure>

Another near miss moves `prefix` inside `upload`, by one, when the new video is the next one. On `gap-then-fill`, videos 2 and 3 are up before video 1. Its arrival should take the run to 3, and this version says 1. One upload can release many waiting videos, so the move must be a loop.

### Cost

An upload writes one mark, so it is O(1). A `longest` call can move `prefix` many times, but `prefix` moves at most n times over all the calls. Each call adds one check that stops the loop. In the counter's grid, no video's column turns green twice. So q calls to `longest` cost O(n + q) in total, which is O(1) amortized: the average per call, over the whole series.

The array takes O(n) space. It has n + 2 slots, so a video's number is its position and slot 0 stays unused. The slot after the last video is always unmarked.
