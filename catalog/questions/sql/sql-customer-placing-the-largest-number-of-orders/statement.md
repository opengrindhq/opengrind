A bakery keeps a list of order pickups. Each row of `bakery_pickups` is one pickup, with its own `pickup_id`. `buyer` is the name of the person who collected the order, and `picked_on` is the day, as text such as '2026-02-01'. Rows with the same `buyer` belong to the same person. No column is ever NULL.

Find the buyer with the largest number of pickups. If several buyers share that number, return all of them. Count pickups, not days: three pickups on one day count as three. If the table is empty, return no rows.

## Output

Two columns: `buyer` and `pickup_count`, the number of pickups that buyer has. One row for each buyer with the largest count, in any order.
