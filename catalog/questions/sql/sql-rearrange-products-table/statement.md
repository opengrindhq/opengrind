A bakery sells loaves at three shops: Harbour, Hill and Mill. Each row of `loaf_prices` is one loaf, with its own `loaf_id` and its price at each shop in `price_harbour`, `price_hill` and `price_mill`. NULL means that the shop does not sell the loaf. A price of 0 is a real price: the loaf is free there.

`loaf_name` is never NULL. Two loaves can have the same name, and each keeps its own rows in the result.

Return one row for each loaf at each shop that sells it, with the loaf's name, the shop's name and the price. A loaf that no shop sells gives no row.

## Output

Three columns: `loaf_name`, `store_name` and `price`. `store_name` is `Harbour`, `Hill` or `Mill`, spelled exactly like that. The rows can come in any order.
