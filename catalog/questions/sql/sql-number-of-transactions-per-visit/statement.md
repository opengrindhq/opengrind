A gym keeps a check-in log and a shop till log. Each row of `checkins` is one visit. `member_code` is the member who came in, and `visit_day` is the day of the visit, as text such as '2026-02-02'. A member can check in more than once on the same day. Each check-in row is a separate visit, even when two rows share a member and a day. Neither column is ever NULL.

Each row of `shop_sales` is one purchase at the shop. `member_code` is the member who bought, `sale_day` is the day of the purchase, as text in the form 'YYYY-MM-DD', and `amount` is what was paid. Neither `member_code` nor `sale_day` is ever NULL.

A purchase belongs to a visit when its `member_code` equals the visit's `member_code` and its `sale_day` equals the visit's `visit_day`. If a member has two visits on the same day, the purchases of that day belong to both of those visits. A purchase that matches no visit is ignored. A visit with no purchases has a count of 0.

For each visit, count the purchases that belong to it. Then, for each whole number n from 0 up to the largest count that any visit has, report how many visits have exactly n purchases. Every number in that range is reported, even when no visit has that count, and then its visit count is 0. If the `checkins` table is empty, nothing is reported.

## Output

Two columns: `sales_count` and `visit_count`. One row for each count from 0 up to the largest visit count, in ascending order of `sales_count`. Each `sales_count` appears once, so the order is fixed.
