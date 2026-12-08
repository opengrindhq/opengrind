A bakery keeps one row for each pickup of an order. Each row of `bakery_pickups` is one pickup. `buyer` is the name of the person who collected it, and `picked_on` is the day it was collected, as text such as '2026-02-01'. Neither column is ever empty. One buyer can have one pickup or many, and several pickups can fall on the same day.

Find the buyer with the largest number of pickups. If several buyers share that largest number, return all of them. Count pickups, not days: three pickups on one day count as three. A buyer with no rows in the table does not appear. If the table is empty, return no rows.

## Output

Two columns: `buyer` and `pickup_count`, where `pickup_count` is the number of pickups that buyer has. One row for each buyer who has the largest count. The rows can come in any order.
