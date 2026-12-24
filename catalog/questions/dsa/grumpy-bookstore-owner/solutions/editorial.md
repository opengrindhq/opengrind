## Score every run

A calm run helps only where the owner would have been grumpy. So the busiest stretch of the day may be a poor choice, and we can't pick the run by looking at the crowds.

The simplest way is to try every run. For each one, go through the whole day and add up the happy visitors. A minute counts if the owner was calm anyway, or if the run covers it. Keep the best total.

The picture below does this for the fourth example, with `minutes = 3`. Each row of the grid is the whole day under one run. Watch the green columns as the rows fill.

<figure data-figure="every-run"></figure>

This is correct, because no run is skipped. But there are `n - minutes + 1` runs, and each one reads all `n` minutes. That is O(n²) time at worst, and O(1) space. A day of 20,000 minutes with a run of 10,000 costs about 200 million checks.

The green columns show the waste. Those visitors are happy in every row, yet we add them again each time.

## Slide the run one minute at a time

Split the day's visitors into two groups. Visitors of calm minutes are happy whatever we pick, so add them once, up front. Visitors of grumpy minutes are happy only if the run covers them. So the question becomes: which run covers the most visitors of grumpy minutes? Call that number what the run saves.

Two neighbouring runs share all but two minutes. When the run moves one minute to the right, one minute joins and one leaves. We keep what the run saves, add the joining minute and take off the leaving one. A calm minute counts as 0 both ways.

In the picture below, watch the grid: after the first row, each row adds only one new cell, in blue. The grey cells were already counted.

<figure data-figure="slide"></figure>

The answer is the visitors who were happy anyway, plus the best saving. This method is called a sliding window, here one of fixed size. The window is the run.

### Why it's correct

The happy-anyway total is the same for every run, so the run that saves the most also gives the best day. The saving is right at every step, because each move makes the only two changes between one run and the next. The loop ends when the last minute has joined, so every run is compared.

Three mistakes are common:

- **Picking the busiest run.** Its visitors may have been happy anyway. The picture below shows this on the same day. The test `total-visitors-trap` catches it too.
- **Adding everyone in the run.** Calm minutes inside the run were already in the first total, so they count twice. In `double-count-trap` this returns 14, and the answer is 12.
- **Taking off a calm minute.** When a calm minute leaves, nothing was added for it, so nothing comes off. In `best-inside`, taking it off anyway returns 102, and the answer is 104.

<figure data-figure="busiest"></figure>

### Cost

One pass adds up the calm minutes. A second pass does one addition and one subtraction a minute. That is O(n) time, whatever `minutes` is. We keep three totals, so the extra space is O(1).
