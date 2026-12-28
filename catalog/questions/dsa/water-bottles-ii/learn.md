## Pattern

Simulation with a greedy choice: play the process out, and take each trade as soon as the pile covers its price.

## Key insight

The price of the next trade is the same however long you wait, and every trade adds one drink. So trade whenever you can. A trade takes `price` empties and gives one back.

## Questions that lead there

1. Show `question`. After you drink these five bottles, what do you hold, and what can it buy?
2. What does the next trade cost after that one? Does it matter how long you wait before making it?
3. So is there any reason to save empties for later?
4. What happens to a bottle you got from a trade, once you drink it?
5. Show `trade-rows` at its start, with 11 bottles and a first price of 2. How many empties are in the pile after the first trade? Step to check, then step through the rest.
6. In the fourth row, where did the empties that pay for the trade come from?
7. When do you have to stop?
8. Show `forgotten-empties`. This version stops one bottle short. Which empties did it miss?
9. Show `pile-shrinks`, then step through it. How much smaller does the pile get with each trade? What does that say about how many trades there can be?

## Traps

- **Forgetting the empty from a new bottle.** Ask: "Where does the bottle go after you drink it?" Let them run `trade-back-counts`.
- **Stopping when the pile equals the price.** Ask: "What can you do when you hold exactly enough empties for one trade?" Let them run `seven-seven`.
- **Raising the price before paying.** Ask: "What does the very first trade cost?" Let them run `trade-back-counts`.
- **Making several trades at one price.** Dividing the pile by the price is right only when the price never changes. Ask: "What does the second trade cost?" Let them run `six-one`.

## Prerequisites

- A loop that runs while a condition holds.
- Following a loop where several counts change together.
