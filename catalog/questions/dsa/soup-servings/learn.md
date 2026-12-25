## Pattern

A chance over random turns, worked out from the amounts left. Solve each pair of amounts once, and use the allowed error to skip the large volumes.

## Key insight

From any amounts, the answer is a quarter of the sum of the answers after each of the four servings. It depends only on what is left, so each pair needs solving once. The servings lean towards A, so the answer climbs towards 1, and from 4,800 ml up 1 is close enough.

## Questions that lead there

1. Show `question`. Each turn is random. What do you need to know to say what can happen next?
2. Every serving is a multiple of 25 ml. What would be an easier way to count the soup?
3. When has the process ended, and what is each ending worth?
4. Show `turns` and step through it. What does a serving do when less is left than it asks for? How do four answers become one?
5. With more soup, can two different orders of servings leave the same amounts? Does the order matter after that?
6. Show `once` and step through it. Which four boxes does each box read? What happens when the box for one of each is needed again, and why is that safe?
7. How many boxes could there be for a billion ml?
8. Compare the four servings in pairs. Which one has no partner? Which soup does that hurt?
9. Show `climb` and step through it. What happens to the green boxes going down the diagonal?
10. The answer may be off by 10^-5. What does that let you do for a large volume?

## Traps

- **Rounding the volume down.** Ask: "How many servings does it take to empty 1 ml?" Let them run `one-ml`.
- **Cutting off too early.** Ask: "How close to 1 is the answer at 4,000 ml, and how close must it be?" Let them run `cut-off-trap`.
- **Counting both empty as 0.** Ask what a tie is worth. Let them run `example-3`.
- **Checking only A first.** If A empty returns 1 before B is looked at, a tie counts as a full win. Let them run `example-3`.

## Prerequisites

- An average of equally likely outcomes.
- Recursion, and remembering answers in a memo.
- What an allowed error of 10^-5 means.
