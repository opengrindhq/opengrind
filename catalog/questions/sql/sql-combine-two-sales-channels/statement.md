A flower shop sells bouquets on its website and at its counter. Each row of `florist_online` is one website sale, and each row of `florist_counter` is one counter sale.

Both tables have the same three columns: `sold_on` (the day of the sale, as text like '2026-05-01'), `bouquet` (its name) and `price` (the pounds paid). None of them is ever NULL. The two tables store these columns in different orders. Either table can be empty.

Return every sale from both tables in one list. Every row is a separate sale, even when another row has the same day, bouquet and price, in the same table or in the other one. Keep them all.

## Output

Three columns: `sold_on`, `bouquet`, `price`. One row for each row of either table. The rows can come in any order.
