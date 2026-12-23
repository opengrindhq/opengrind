Each row of `hall_bookings` is one booking of one hall, and `booking_id` is unique. `hall_code` names the hall, for example 'North'. `starts_at` and `ends_at` are text in the form 'YYYY-MM-DD HH:MM:SS'. No column is ever NULL, and `ends_at` is always later than `starts_at`.

Two bookings of the same hall overlap when they share some time. If one ends at the exact moment the other starts, they do not overlap. Bookings of different halls never overlap.

Merge the overlapping bookings of each hall into blocks. Overlap can chain: if A overlaps B, and B overlaps C, all three are in one block, even when A and C do not overlap each other. A booking that overlaps no other is a block of its own.

A block starts at the earliest start of its bookings and ends at their latest end. Return one row for each block.

## Output

Three columns, in this order: `hall_code`, `merged_start` and `merged_end`. Order the rows by `hall_code` from A to Z, then by `merged_start` from earliest to latest.
