A bakery keeps one row for each shift that a baker works. Each row of `bakery_shifts` is one shift, with the `baker` who worked it and the times `starts_at` and `ends_at`. Both times are text such as '2026-05-04 08:00:00', and every shift ends after it starts. No column is ever NULL. A baker can work several shifts, including several on one day, and two shifts can be exactly the same.

Two shifts of the same baker overlap when they share some stretch of time with a length above zero. A shift that ends at 12:00 and another that starts at 12:00 only touch, so they do not overlap. A shift that lies entirely inside another shift overlaps it. Shifts of different bakers never count against each other, even when their times clash.

For each baker, count the shifts of that baker that overlap at least one other shift of the same baker. A shift is counted once, however many shifts it overlaps. Every baker who has at least one row in the table must appear, and a baker whose shifts overlap nothing is shown with 0. An empty table gives no rows.

## Output

Two columns: `baker` and `overlapping_shifts`. One row for each baker, in ascending order of `baker`. Each baker appears once.
