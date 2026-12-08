## Pattern

Guess the answer, check the guess by counting, and search over the guesses.

## Key insight

Instead of placing stations one at a time, ask whether every gap could be at most `d`. One gap of length `g` needs `ceil(g / d) - 1` new stations to reach that. Add the counts over all gaps. If the total is at most `k`, the guess works. A bigger guess never needs more stations, so the smallest guess that works is the answer.

## Questions that lead there

1. Before adding anything, which gap decides the answer?
2. Does a station placed in the widest gap always help as much as possible? Make a small example to test it.
3. If every gap must be at most `d`, how many stations does a gap of length `g` need?
4. As `d` gets bigger, do the stations needed go up or down?
5. How would you search for the smallest `d` that works?

## Traps

- **Halving the widest gap every time.** Ask: "If the widest gap is still widest after one station, is halving it always the best next move?" Let them run `halving-trap`.
- **Taking the answer from the widest gap alone.** Let them run `two-equal-widest`, where the answer is set by a gap that is not helped by any station.
- **Counting pieces instead of stations.** Let them run `one-station-widest`, where a gap that already fits needs no station.

## Prerequisites

- Division and rounding up with decimal numbers.
- Searching for the point where a count changes.
