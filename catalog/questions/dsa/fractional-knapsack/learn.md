## Pattern

Fill a limit with the best pieces first, when pieces can be cut. Rank by value per unit of weight, not by value or by weight alone.

## Key insight

An item is a pile of one-unit pieces, each worth value ÷ weight. Filling the room with the best pieces first can't be beaten: any swap puts in a piece worth the same or less.

## Questions that lead there

1. Show `question`. What are you allowed to do with an item here that you can't always do?
2. If the knapsack held one unit of weight, which item should that unit come from?
3. An item is worth 40 and weighs 8. What is one unit of it worth?
4. Show `pick-best` at its start. Which cells would you pack first? Now step through it.
5. In the last round, the item doesn't fit whole. What do you do with it?
6. Look at the table of rounds. How many looks is that for 100,000 items? What work is repeated?
7. Does an item's value per unit ever change? What could you do once, before you start?
8. Show `sorted-fill`, then step through it. Why does the walk never have to go back up?
9. The knapsack is full. Can you swap one unit inside for one outside and gain?
10. Show `value-first`, then step through it. Which units were left outside, and why do they matter?

## Traps

- **Taking the most valuable item first.** Ask what one unit of each item is worth. Let them run `value-trap`.
- **Taking the lightest item first.** Ask: "What does the light item leave for the heavy one?" Let them run `lightest-first-trap`.
- **Packing the last item whole.** Ask how much room is left before it goes in. Let them run `example-3`, where the only item doesn't fit.
- **Dividing integers.** In some languages 7 / 3 is 2. Ask what that does to the order and to the total. Let them run `example-3`.

## Prerequisites

- Sorting with a custom key.
- Dividing two integers to get a decimal.
- Keeping a running total and stopping at a limit.
