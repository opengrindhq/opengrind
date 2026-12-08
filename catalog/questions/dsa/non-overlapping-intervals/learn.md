## Pattern

A set of intervals on a line, where you must choose which ones to give up. Sort them so that each choice can be made once, from left to right.

## Key insight

When two intervals share a stretch, keep the one that finishes first. It blocks the least of the line for the intervals that come after it, so it is never worse to keep it.

## Questions that lead there

1. If two intervals share a stretch, can both stay?
2. Of a pair, which one would you rather keep, and why?
3. If you sort by start, what happens when a long interval comes first and blocks several short ones?
4. If you sort by end, what does the last kept interval tell you about the next one?
5. Do two intervals that meet at a single point share a stretch?

## Traps

- **Keeping the long interval.** Ask what a long interval blocks. Let them run `long-first-trap`.
- **Shortest first.** Ask whether a short interval can sit across two others that do not overlap each other. Let them run `middle-short-trap`.
- **Touching counts as overlap.** Ask what the statement says about intervals that meet at a point. Let them run `touching-chain`.

## Prerequisites

- Sorting a list of pairs by one of the two numbers.
- Greedy choices, and a short argument that a choice never hurts.
- Comparing two intervals for overlap.
