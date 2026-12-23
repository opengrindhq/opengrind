A school canteen records the stock it buys. Each row of `canteen_purchases` is one purchase: `item_name` is what was bought, `bought_on` is the date as text, such as '2024-05-14', and `pounds_spent` is what it cost, which can have more than two decimals. No column is ever NULL, and `pounds_spent` is always above 0. An item can be bought many times in one year, and not at all in another. Rows with the same `item_name` are the same item.

For each item, and each calendar year in which it was bought, find two numbers:

- **The year's spend:** the sum of `pounds_spent` for that item in that year, rounded to two decimal places.
- **The growth on the previous calendar year, as a percentage:** this year's spend minus the previous year's, divided by the previous year's, times 100. Work it out from the unrounded sums, then round it to one decimal place. A fall gives a negative growth.

The previous calendar year is always the year just before, even if the item was not bought in it. In that case the growth is NULL. So an item's first year always has a growth of NULL.

If the table is empty, nothing is returned.

## Output

Four columns, in this order: `item_name`, `sales_year` (an integer), `yearly_spend`, `growth_percent`. One row for each item and year with at least one purchase, ordered by `item_name`, then `sales_year`, both ascending.
