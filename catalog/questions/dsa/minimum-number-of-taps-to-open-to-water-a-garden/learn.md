## Pattern

A greedy sweep over intervals: grow the watered part from one end, always with the usable stretch that ends last.

## Key insight

The ground just past the watered part needs a tap that starts inside it. Of those taps, the one that gets furthest waters everything new the others would. So opening it is always safe.

## Questions that lead there

1. Show `question`. Which taps water point 0?
2. You must open one of them. Which one, and what do you lose by leaving the others closed?
3. The watered part now ends at 5. Why can't the next tap be one that starts at 6?
4. So which taps are usable, and which do you open? Show `next-tap`, then step through it.
5. After two steps, could any other two taps have watered more?
6. Look at the grid in `next-tap`. In a garden of 10,000, how many looks is that when 5,000 taps are opened? Which looks were wasted?
7. If two taps start at the same point, do we need both? Show `by-start`, then step through it.
8. When the watered part grows, which boxes are new? Show `sweep`, then step through it.
9. What if the new boxes bring nothing past the watered part? Show `gap`, then step through it.
10. Is the tap that stands where the watered part ends always the one to open? Show `edge`, then step through it.

## Traps

- **Opening the tap at the edge.** Ask: "What do the taps on either side of that point water?" Let them run `edge-tap-trap`.
- **Taking the furthest end anywhere.** Ask whether the ground before that tap's stretch is wet. Let them run `far-reach-trap`.
- **Looping forever on a gap.** Ask what changes in a step that opens nothing useful. Let them run `nothing-reaches`.
- **Checking only the whole points.** In `nothing-reaches` every whole point is watered by its own tap, but the ground between is dry.

## Prerequisites

- Intervals on a line, and what a gap between two of them means.
- A single pass over a list while keeping the largest value so far.
- Saying why a greedy step is safe, at least informally.
