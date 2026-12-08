Each order is a list `[customerName, tableNumber, foodItem]`. The customer's name never changes the answer. A table number is written as text, for example `"12"`.

Build a display table from the orders:

- The first row is a header. It starts with `"Table"`, followed by every food item that appears in the orders, sorted alphabetically. Sort by plain character codes, so capital letters come before lowercase letters.
- Each later row is one table that has at least one order. Its first entry is the table number. The rest are how many of each food item that table ordered, in the same column order as the header. Count every order, even when it repeats an earlier one.
- Rows are sorted by table number as a number, so table `9` comes before table `10`.

Return the table as a list of rows. Every entry is a string.

## Constraints

- `1 <= orders.length <= 5 * 10^4`
- `orders[i].length == 3`
- Each customer name and each food item is `1` to `20` characters long.
- Customer names and food items use only letters and spaces.
- Each table number is an integer from `1` to `500`, written without leading zeros.
