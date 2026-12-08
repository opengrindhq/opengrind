A concert hall keeps a list of bookings. Each row of `hall_bookings` is one booking in one hall. `hall_code` names the hall, for example 'North'. `starts_at` and `ends_at` give the start and the end of the booking, as text in the form 'YYYY-MM-DD HH:MM:SS'. No column is ever NULL, and `ends_at` is always later than `starts_at`. Two halls can be booked at the same times, and they are still separate halls.

Two bookings in the same hall overlap when they share at least one moment in time. A booking that ends at the exact moment another starts does not overlap it. Overlap can chain: if booking A overlaps booking B, and B overlaps booking C, then A, B and C belong together even when A and C do not overlap each other.

For each hall, merge the bookings that overlap, directly or through a chain, into blocks. A block starts at the earliest start of its bookings and ends at the latest end of its bookings. A booking that overlaps no other booking is a block on its own. Never merge bookings from different halls.

Return one row for each block, with its hall, its start and its end.

## Output

Three columns: `hall_code`, `merged_start`, `merged_end`. One row for each block, in ascending order of `hall_code`, then in ascending order of `merged_start`. Within one hall no two blocks share a start, so this order is the only one possible.
