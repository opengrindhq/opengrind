A restaurant keeps its orders as a list. Each order is `[customerName, tableNumber, foodItem]`, all three written as text. The customer's name never changes the answer.

Build a display table that counts what each table ordered:

- The first row is the header: `"Table"`, then every different food item in the orders, sorted by character codes. Capital letters come before lowercase ones, and `"Tea"` and `"tea"` are different items.
- Then comes one row for each table number that has an order. It starts with the table number, followed by how many of each food item that table ordered, in the header's order. An item the table never ordered counts as `"0"`.
- These rows are sorted by table number as a number, so table `9` comes before table `10`.

Every order counts, even one that repeats an earlier order exactly.

Return the display table as a list of rows. Every entry is a string.

<figure data-figure="question"></figure>

## Constraints

- `1 <= orders.length <= 5 * 10^4`
- `orders[i].length == 3`
- Each customer name and each food item is `1` to `20` characters long.
- Customer names and food items use only letters and spaces.
- Each table number is an integer from `1` to `500`, written without leading zeros.
