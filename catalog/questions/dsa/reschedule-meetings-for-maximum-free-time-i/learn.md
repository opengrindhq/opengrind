## Pattern

A fixed-size sliding window, over the free gaps and not over the meetings.

## Key insight

Moving `k` neighbouring meetings to one side joins the `k + 1` gaps around them into one stretch. The meetings keep their lengths, so no free time is lost. The answer is the largest sum of `k + 1` neighbouring gaps, and one running total finds it in a single pass.

## Questions that lead there

1. Show `question`. Where is the free time in this event, and how many separate stretches is it in?
2. Slide one meeting left until it touches the one before. What happens to the gap on its left? And to the one on its right?
3. How many gaps does one move join? How many do two moves of neighbours join?
4. Show `join`, then step through it. At each step, ask for the green length before moving on.
5. Could moving two meetings that are far apart make a longer stretch than moving two neighbours? What stays in between?
6. What does adding up every window cost for 100,000 meetings and a large `k`?
7. Put the first two windows side by side. Which gaps are in both?
8. Show `slide`, then step through it. At each step, ask for the new total first.
9. Which gap has to enter last? Where must the loop stop?

## Traps

- **The gap after the last meeting is missing.** Show the no-tail picture and ask what the red stretch is. Let them run `tail-gap-trap`.
- **The gap before the first meeting is missing.** Ask where the free time starts when the first meeting starts late. Let them run `move-everything`.
- **A window of k gaps.** Ask how many gaps one moved meeting touches. Let them run `two-meetings-k1`.
- **Taking the longest gaps anywhere.** Ask what stands between two gaps that are far apart. Let them run `best-inside-wide`.
- **The last window is skipped.** Ask which gap the loop reads last. Let them run `equal-gaps`.

## Prerequisites

- Lists, and positions counted from zero.
- Keeping a running total in a loop.
