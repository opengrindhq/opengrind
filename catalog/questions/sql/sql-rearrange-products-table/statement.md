A bakery sells loaves at three shops: Harbour, Hill and Mill. Each row of `loaf_prices` is one loaf. Its price at each shop sits in its own column: `price_harbour`, `price_hill` and `price_mill`. A NULL price means the loaf is not sold at that shop. A price of 0 is a real price, so the loaf is free there, and it must be kept. Two loaves can have the same `loaf_name`, since each loaf has its own `loaf_id`.

Return one row for each loaf sold at each shop, with three columns: the loaf's name, the shop name and the price there. Leave out every shop where the loaf has a NULL price. Shop names are spelled `Harbour`, `Hill` and `Mill`.

## Output

Columns `loaf_name`, `store_name` and `price`. One row for each loaf and shop that has a price. The rows can come in any order.
