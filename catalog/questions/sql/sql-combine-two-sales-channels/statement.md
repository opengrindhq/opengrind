A flower shop sells bouquets in two places: its website and its counter in the shop. Each row of `florist_online` is one website sale. Each row of `florist_counter` is one counter sale. Both tables hold `sold_on` (the day of the sale, as text in the form 'YYYY-MM-DD'), `bouquet` (the name of the bouquet) and `price` (the pounds paid). None of these three columns is ever NULL. The two tables list their columns in different orders, so match the columns by name. Either table can be empty.

Return one list of all the sales from both tables, with the columns `sold_on`, `bouquet` and `price`. Keep every row from each table. If the same sale, with the same day, bouquet and price, is in both tables, it appears once for each table it is in. Do not remove repeated rows.

## Output

Three columns: `sold_on`, `bouquet`, `price`. One row for each row of either table. The rows can come in any order.
