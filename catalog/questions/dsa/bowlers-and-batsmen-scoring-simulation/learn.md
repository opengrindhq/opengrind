## Pattern

Direct simulation: settle each pair by the rules, and keep a few running counts for each batsman.

## Key insight

A delivery depends on two powers only, and the answer asks only for counts. So settle a delivery, add it to one count, and forget it.

## Questions that lead there

1. Show `question`. How many deliveries does each batsman face?
2. What do you need to know to settle one delivery? Does it matter what happened before it?
3. Batsman 8 meets bowler 4. Which of the four rules are true for him? Which one decides, and why?
4. Show `scorecard`, then step through it. Before each step, say which rule will hold.
5. The card is full. How do you get one batsman's runs from his row? Show `count-rows`, then step through it.
6. Which bowler gave the six: does the answer ever ask? What could you keep instead of the card?
7. Show `running-counts`, then step through it. What changes at each delivery, and what stays?
8. What must happen before the next batsman's first delivery?
9. What is the average of a batsman who was never out?

## Traps

- **Missing the exact double.** Ask: "Is 6 at least double 3?" Let them run `exact-double-six` for a six, and `exact-double-out` for an out.
- **Checking for one run first.** A six passes that test too, so it is scored as a single run. Let them run `exact-double-six`.
- **Carrying the counts over.** The second batsman starts with the first one's runs. Let them run `example-1`.
- **Dividing by zero.** A batsman who was never out has no outs to divide by. Let them run `example-1`.
- **Rounding the average up or to the nearest.** Let them run `average-rounds-down`, where 7 over 2 must give 3.

## Prerequisites

- Loops, and one loop inside another.
- An if and else chain, where the first true test wins.
- Division that rounds down.
