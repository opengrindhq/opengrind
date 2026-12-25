## Pattern

Dynamic programming along a row, with one least total for each state the row can be in. Here the state is two things: the last house's colour and the number of neighborhoods so far.

## Key insight

Two paintings of the same houses with the same last colour and the same count face the same future. So only the cheaper one matters, and the next house builds on one number per pair.

## Questions that lead there

1. Show `question`. Which houses can we choose for, and what does house 0 cost?
2. Would you give each house its cheapest colour? Count the neighborhoods in that row. Is it the number we need?
3. If no colour is safe to pick by its price, what do you have to try?
4. Show `every-painting`, then step through it. When does the count in a box go up? Why is a finished row crossed out?
5. At the last step, look at the two orange boxes. What do they share? Could the dearer one ever win?
6. So what do you need to remember about the houses so far? How many pairs is that for one house?
7. Show `extend`, and step to house 2. A new box ends in some colour with some count. Which box can it join? What count must it have to start after another colour?
8. Why is the box of its own colour, with one fewer, crossed out?
9. Step through the rest. What changes for a house that already has a colour?
10. Go back to house 2 with three neighborhoods. Which total do colours 1 and 3 start after? Why can't colour 2? How many totals per count does the next house need, then?
11. Which totals can be the answer, and what if they are all `∞`?

## Traps

- **Charging painted houses.** Ask: "What do you pay for a house that already has a colour?" Let them run `one-house-painted`.
- **Accepting fewer neighborhoods.** Ask: "Does the target say exactly, or at most?" Let them run `all-free-two`.
- **Always the cheapest colour.** Ask: "How many neighborhoods does that row have?" Let them run `greedy-trap`.
- **Starting after the same colour.** Ask: "Two houses side by side in one colour: is that one neighborhood or two?" Let them run `all-free-one` and `all-free-two`, and see which one goes wrong.

## Prerequisites

- Loops over a grid of rows and columns.
- Recursion, and why working out the same answer twice is wasteful.
- Finding the smallest and second smallest of a list.
