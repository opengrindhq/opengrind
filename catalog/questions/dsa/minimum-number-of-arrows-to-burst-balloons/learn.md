## Pattern

Greedy on sorted intervals. Sort by right end, then decide each balloon once, comparing its start with the last arrow.

## Key insight

Shoot the balloon that ends first at its right end. No arrow that bursts it can stand further right, and sliding one there never loses a balloon, because all the others end there or later.

## Questions that lead there

1. Show `question`. Where could one arrow stand to burst two of these balloons? Does an arrow at the very end of a balloon burst it?
2. Look at the balloon that ends first. Some arrow must burst it. How far right can that arrow stand?
3. Show `slide` up to the arrow at the balloon's start. Which balloons does it burst, and which does it just miss?
4. Slide that arrow to the balloon's end. Can it lose a balloon it burst before? Why not? Show the last stage.
5. That arrow is placed. What do you do with the balloons left? Show `rounds`, then step through it.
6. How much does each round read? What does that come to for 100,000 balloons that need an arrow each?
7. In which order did the rounds need the balloons? How could you get that order once?
8. Now you walk in that order. What is the one thing to remember about the arrows so far? Show `walk`, then step through it.
9. The next balloon starts before the last arrow. Why must that arrow have burst it?
10. Look at the green balloons at the end of `walk`. Do any two share a point? What does that say about the fewest arrows?
11. What if you joined overlapping balloons into one stretch and shot once for each? Show `merged`, then step through it.

## Traps

- **Merging overlapping balloons into one.** Ask whether one arrow can burst three balloons that overlap only in a chain. Let them run `chain-of-overlaps`.
- **Counting a touch as a miss.** Ask whether an arrow at 2 bursts a balloon that starts at 2. Let them run `touching-pair`.
- **Sorting with a subtraction in Java or C++.** Ask how far apart two ends can be, and whether that fits in 32 bits. Let them run `extreme-ends-overlap`.

## Prerequisites

- Sorting a list of pairs by one of the two numbers.
- Telling whether a point lies inside an interval whose ends count.
- Saying why a greedy step is safe, at least informally.
