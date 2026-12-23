Each row of `bakery_shifts` is one shift worked by one `baker`, from `starts_at` to `ends_at`. Its `shift_id` is unique. Both times are text such as '2026-05-04 08:00:00', and every shift ends after it starts. No column is NULL. A baker can have two shifts with exactly the same times.

Two shifts overlap when they share some time. A shift that ends at 12:00 and one that starts at 12:00 only touch, so they do not overlap.

For each baker, count the shifts that overlap at least one other shift of the same baker. Count a shift once, however many it overlaps. A baker whose shifts overlap nothing gets 0.

## Output

Two columns: `baker` and `overlapping_shifts`. One row for each baker in the table, in ascending order of `baker`.
