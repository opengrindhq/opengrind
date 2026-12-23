## Pattern

Binary search on the answer: guess the largest distance, count the stations it needs, and halve the range of guesses.

## Key insight

Placing stations is hard, but checking a length `d` is easy. A gap of length `g` needs `ceil(g / d) - 1` stations, and the gaps don't affect each other. A longer `d` never needs more stations, so one check rules out every length on one side.

## Questions that lead there

1. Show `question`. Before adding anything, which gap decides the answer?
2. Where would you put the first station? And the next? Show `halving`, then step through it.
3. The gap of 27 got four stations. Where would you put four stations to cut it best?
4. So which gap gets each station, and what happens to the stations already in it? Show `cut-again`, then step through it.
5. How much work is that for 5,000 stations and `k` at 100,000?
6. Turn it round. If no distance may be longer than 6, how many stations does a gap of 27 need? Show `one-guess`, one group at a time.
7. As the allowed length grows, can the number of stations ever go up?
8. So what does one try tell you about all the longer lengths, or all the shorter ones? Show `close-in`, then step through it.
9. The lengths can be fractions. When is it safe to stop?

## Traps

- **Halving the widest gap every time.** Ask: "If one gap gets exactly two stations, where do they go?" Let them run `halving-trap`.
- **Assuming every station helps.** Let them run `two-equal-widest`: two gaps or more tie for widest, so one station changes nothing.
- **Counting pieces instead of stations.** A gap that already fits needs no station. Let them run `one-station-widest`.
- **Stopping too early.** Ask how wide the range is after eight rounds. Let them run `example-4`.

## Prerequisites

- Division and rounding up with decimal numbers.
- Binary search on a sorted list.
