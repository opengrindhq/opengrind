## Pattern

State machine dynamic programming: keep the most cash for each stage of the plan, and update every stage once a day.

## Key insight

We don't need to know when the first trade was sold, only the most cash it left. So the second buy starts from that cash, and four numbers are enough.

## Questions that lead there

1. Show `question`. With only one trade allowed, how would you find the best one?
2. Here the best single trade is 2 to 12, for 10. Can two trades make more?
3. Two trades can't overlap. What does that say about the days between the first sale and the second buy?
4. Fix one day as the split. What do you need from each side? Show `every-split`, then step through it.
5. What does that cost for 100,000 days? What work is repeated when the split moves by one day?
6. List every move a plan with two trades makes, in order. Show `stages` up to the boxes.
7. What does each move do to your cash? Show the arrows.
8. Two plans are both in the first sale stage, one with more cash. Do you need to remember both?
9. For one stage on one day, what are the two choices?
10. Show `day-by-day`, then step through it. On day 3, where does the 3 in the second buy come from?
11. What should each stage hold before the first day? Show `only-falls`, then step through it.

## Traps

- **Only one trade.** Ask: "Can a second trade fit after the first one is sold?" Let them run `two-dips`.
- **Adding daily rises.** Ask: "Does a trade have to last a single day?" Let them run `rising`.
- **Letting a buy cost nothing.** Ask what a sale could earn before any purchase. Let them run `falling`.
- **Taking the best trade first.** Ask what happens when the best single trade spans two good rises. Let them run `straddle-trap`.

## Prerequisites

- One pass over a list, keeping the lowest price so far.
- Keeping a few running values, where each one is worked out from the one before it.
