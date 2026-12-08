You can buy some of the stocks now. Stock `i` costs `present[i]` now, and next year it will be worth `future[i]`. Each stock can be bought at most once.

The total cost of the stocks you buy must not be more than `budget`. Next year you sell everything you bought. The profit on a stock is `future[i] - present[i]`, which can be negative. A stock you don't buy adds nothing.

Return the largest total profit you can get. Buying nothing gives a profit of 0.

## Constraints

- `1 <= present.length == future.length <= 100`
- `1 <= present[i] <= 1000`
- `1 <= future[i] <= 2000`
- `0 <= budget <= 1000`
