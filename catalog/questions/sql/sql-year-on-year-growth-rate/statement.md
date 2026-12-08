A school canteen keeps one row for each purchase of stock. Each row of `canteen_purchases` is one purchase. `item_name` is the product bought, `bought_on` is the date as text such as '2024-05-14', and `pounds_spent` is what the canteen paid for that purchase. Neither column is ever NULL, and every `pounds_spent` is above 0. An item can be bought many times in one year, and it can have no purchases in some years. Two rows with the same `item_name` are the same item.

For each item, and for each calendar year in which that item was bought at least once, give the year's total spend: the sum of `pounds_spent` over that item's purchases in that year.

Also give the growth on the previous calendar year, as a percentage. The previous calendar year is the year just before this one, even if the item was not bought in it. Growth is the change from the previous year's total to this year's total, divided by the previous year's total, times 100. A fall gives a negative growth. If the item was not bought in the previous calendar year, or this is the item's first year in the table, the growth is NULL.

Round the year's total to two decimal places. Round the growth to one decimal place, after working it out from the unrounded totals. If the table is empty, nothing is returned.

## Output

Four columns, in this order: `item_name`, `sales_year` (the year as an integer), `yearly_spend`, `growth_percent`. One row for each item and year with at least one purchase. Order the rows by `item_name` ascending, then by `sales_year` ascending. Each item and year appears once.
