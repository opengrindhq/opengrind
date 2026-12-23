## Widen from every start bar

A wide rectangle is capped by its shortest bar. A tall one is usually narrow. We can't tell by looking which run of bars strikes the best balance.

So start by measuring every run. Choose a first bar, then take in one more bar to the right at a time. Keep the shortest bar seen so far. The area is that height times the number of bars.

The picture below does this on the fourth example. Its grid has one cell for every run, and each step fills a row.

<figure data-figure="every-run"></figure>

No run is skipped, so the answer is right. But 100,000 bars have about 5 billion runs. That is O(n²) time and O(1) space, which is too slow.

## Close rectangles with a stack of rising bars

Every best rectangle touches the top of its shortest bar. If it didn't, it could be taller. So instead of trying every run, let each bar set the height once, and stretch as far as that height fits.

It must stretch both ways. The picture below shows what goes wrong when we only stretch right.

<figure data-figure="right-only"></figure>

Scanning left and right from every bar would fix that, but it can still cost O(n²). Here is the idea that saves the scan. **A rectangle can keep growing until a shorter bar arrives, so that is the moment to measure it.**

Walk the row once and keep the rectangles that are still open, each as its start and its height. When a bar arrives, close every open rectangle at least as tall as it. Each one runs from its start to the bar before the arrival.

Then the new bar opens its own rectangle. The bars it just closed were at least as tall, so its height fits under them too. It takes over the start of the last one closed. If it closed none, it starts at its own position. In the picture below, watch bar 3 open a rectangle that starts at 1.

<figure data-figure="open-rectangles"></figure>

The tallest open rectangle is always the newest, so we only touch the end of the list. That makes it a stack. Because its heights always rise, it is called a monotonic stack.

### Why nothing is missed

The last picture shows the same run beside the grid of every run. Each closed rectangle settles all the runs that its bar holds down. They are no taller and no wider, so one measurement covers them all.

<figure data-figure="settled"></figure>

Two slips break this:

- **Stopping at the last bar.** On `heights = [1, 2, 3]` nothing shorter ever arrives, so nothing is measured and the code returns 0. The added bar of height 0 closes them all, and the answer is 4.
- **Starting a new rectangle at its own bar.** After closing taller ones, it must start where the last of them did. On `heights = [2, 1, 2]`, bar 1 would start at 1 and give 2. It really starts at 0 and gives 3.

### Cost

Each bar opens one rectangle, and that rectangle is closed at most once. One arriving bar may close many, but over the whole row there are at most n closings. So this is O(n) time. When the bars only rise, all of them wait on the stack, so it is O(n) space.
