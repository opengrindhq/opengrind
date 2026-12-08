## Pattern

A walk from left to right, where each climb must be paid for and the payment choice can be changed later.

## Key insight

A ladder pays for any climb, so it is worth most on the biggest one. Keep the climbs covered by ladders so far. When you run out of ladders, the smallest covered climb is the cheapest one to move to bricks. Every other covered climb keeps its ladder.

## Questions that lead there

1. Walk the row. Where do you have to pay, and what are your choices at each climb?
2. Suppose you could see every climb at once. Which ones would you give ladders to?
3. Does a ladder help more on a small climb or a big one? Why does that matter?
4. Once you have used all the ladders and a new climb comes, which earlier climb is the cheapest to pay with bricks?
5. What does moving that climb to bricks cost you, and what does it leave covered?

## Traps

- **Ladders on the first climbs.** Ask: "Is the first climb always the one a ladder should cover?" Let them run `ladder-on-largest-trap`.
- **Bricks on every climb they can cover.** Ask: "What if a small climb uses up the bricks a big one needed?" Let them run `bricks-first-trap`.
- **Counting a downhill step.** Ask: "Does a step down cost bricks?" Let them run `fall-then-climb`.
- **Equal heights.** A flat step is free. It should never join the climbs at all. Let them run `plateau-duplicates`.

## Prerequisites

- Walking an array once while keeping a running state.
- The idea of a priority queue or heap, at least as a black box.
- Saying why a greedy choice is safe, at least informally.
