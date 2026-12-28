You have `num_bottles` full water bottles. When you drink a full bottle, it becomes an empty one.

You can also trade empty bottles for a full one. The first trade costs `num_exchange` empties and gives you one full bottle. After every trade the price goes up by one empty, so each price is used only once. You can trade whenever you hold enough empties for the current price.

The bottles you get from trades also become empties when you drink them.

Return the largest number of bottles you can drink.

<figure data-figure="question"></figure>

## Constraints

- `1 <= num_bottles <= 100`
- `1 <= num_exchange <= 100`
