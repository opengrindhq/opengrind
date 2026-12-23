A gym keeps two logs. Each row of `checkins` is one visit: `member_code` is the member who came in, and `visit_day` is the day. A member can check in more than once on the same day, and each check-in is a separate visit.

Each row of `shop_sales` is one purchase in the gym's shop: `member_code` is the member who bought, `sale_day` is the day, and `amount` is the price paid. Days are text in the form 'YYYY-MM-DD'. No column in either table is ever NULL.

A purchase belongs to a visit when both the member and the day are the same. If a member has two visits on one day, that day's purchases belong to both. A purchase that matches no visit is ignored.

Count the purchases that belong to each visit; a visit can have 0. Then, for every whole number from 0 up to the largest count, report how many visits have exactly that count. A number that no visit has is still reported, with 0 visits.

## Output

Two columns: `sales_count`, the number of purchases, and `visit_count`, the number of visits with exactly that many. One row for each number, in ascending order of `sales_count`. If `checkins` is empty, the result has no rows.
