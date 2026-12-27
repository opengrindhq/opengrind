## Pattern

Fix the number of drops, count the floors they can settle, and take the first number that reaches `n`.

## Key insight

A drop made with `m` drops left can have at most `m - 1` floors to climb below it. So it settles `m` floors, and the next drop settles one floor fewer. The answer is the first `m` where `1 + 2 + ... + m` reaches `n`.

## Questions that lead there

1. Show `question`. How many values can `f` have in a building of 3 floors?
2. One egg is broken and floors 1 to 5 are in doubt. Where do you drop the last egg? What goes wrong if you skip a floor?
3. You have both eggs and 6 floors, and you drop from floor `x`. What is left if the egg breaks? What is left if it survives?
4. Which of the two do you have to count? Show `first-drop`, then step through it. At the last step, why does floor 3 win?
5. Say the first egg goes up 3 floors at a time in a building of 10. Which break costs the most? Show `equal-gaps`, then step through it.
6. What should happen to the gaps as drops are used up?
7. You have 4 drops left. If this drop breaks the egg, how many floors can the last egg still climb? How tall can the gap be?
8. How many floors can you settle with one drop left? With two? Show `grow-gaps`, then step through it.
9. What do 4 drops settle in all? What if the building had 11 floors?

## Traps

- **Halving the floors every time.** Ask: "The first egg broke. Can the last egg halve what is left?" Let them run `eleven-floors`: halving says 4, and the answer is 5.
- **Equal gaps.** Ask what a break on the third drop costs in all. Let them run `example-3`: gaps of 3 need 5 drops, and the answer is 4.
- **Rounding down.** The total must reach the number of floors. Let them run `four-floors`: the largest total that fits belongs to 2 drops, and the answer is 3.
- **One drop too many on an exact fit.** Let them run `example-1`: a loop that goes on until the total passes the number of floors gives 3, and the answer is 2.

## Prerequisites

- Filling in answers from smaller ones.
- Planning for the worse of two outcomes.
- The sum of the whole numbers from 1 to `m`.
