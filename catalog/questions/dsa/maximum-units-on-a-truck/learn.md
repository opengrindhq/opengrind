## Pattern

Fill a limited space with items that have different values, where each item takes up the same room. Take the most valuable items first.

## Key insight

Every box takes the same room in the truck, so the number of units per box is the only thing that matters. Load the types with the most units per box first. Taking a box of a weaker type never helps when a stronger box is still in stock, because the stronger box gives more for the same space.

## Questions that lead there

1. If the truck held only one box, which type would you pick?
2. Two types take the same room. How do you compare what they give?
3. After you load the best type, does the second-best type still hold its place in the order?
4. What happens to the answer if the best type is listed last in the input?
5. How many boxes of the best type fit, and when do you move on?

## Traps

- **Most boxes first.** Ask: "Is a type with more boxes always worth more?" Let them run `most-boxes-trap`.
- **Input order.** Ask what the order of the input tells you about units. Let them run `input-order-trap`.
- **Truck bigger than the stock.** Ask what happens when every box fits and room is left over. Let them run `example-3`.
- **Truck room.** Ask what happens when the room runs out partway through a type. Let them run `many-boxes-small-room`.

## Prerequisites

- Sorting a list by a key.
- Why a greedy step is safe, at least informally.
