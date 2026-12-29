## Pattern

A prefix sum, where each running total says how much must cross the next gap.

## Key insight

A gap is the only way between the houses on its left and the houses on its right. So the sum of the left side, without its sign, is exactly how many units cross it. The cost is those counts added over all gaps.

## Questions that lead there

1. Show `question`. Which houses send money, and which take it?
2. What does moving 3 units over a distance of 2 cost? How many gaps does each unit cross?
3. What if every house just uses the nearest room? Try it on the first example. What happens to house 4?
4. Say one unit goes right over a gap and another goes left over it. What if they trade destinations?
5. So who should take the leftmost room? Show `moves`, then step through it.
6. At the last step, add up the numbers in the gaps. Why do they give the total cost?
7. Show `walk` at its start and look at the first gap. Can you tell how many units cross it without choosing a move?
8. Add the next house to the left side. What crosses the gap after it? Step through `walk`, and guess before each step. What does house 3, which holds 0, change?
9. Below zero or above zero: what does the sign tell you, and does it change the price? Show `signed`, then step through it.

## Traps

- **Keeping the sign.** Ask: "Is a unit cheaper when it moves right?" Let them run `signed-cancel`.
- **Sending money to the nearest room.** Ask: "Who else needs that room?" Let them run `example-1`.
- **Skipping houses that hold 0.** Ask: "Does the money pay to walk past an empty house?" Let them run `far-apart`.
- **Adding the amounts and not the sums.** Ask: "Does this see how far the money goes?" Let them run `rising-black-then-white`.
- **A total too small for the answer.** In C++ and Java, ask: "How large can the total get with 50,000 full white houses, then 50,000 full black ones?" Let them run `max-halves`.

## Prerequisites

- Arrays and a single pass over them.
- A running total.
- Absolute value.
