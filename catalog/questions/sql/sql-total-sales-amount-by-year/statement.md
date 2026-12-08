A shop sells day passes for hire tools. Each row of `day_rate_sales` is one sale period. The product named in `product_name` was sold at `daily_price` pounds per day, for every calendar day from `from_day` to `to_day`. Both ends are included. Dates are text in the form 'YYYY-MM-DD'. A period can run across the end of a calendar year, and `to_day` is never before `from_day`. No column is ever NULL. One product can have several periods, with gaps between them, but its periods never overlap. The table can be empty.

For each product and each calendar year, add up the amounts earned on the days of that year. A period earns `daily_price` for each of its days, and the periods of one product never share a day. Every calendar day counts, including 29 February in leap years. A year is reported for a product only if one of its periods has a day in that year. Round only the final total for each product and year, to two decimals. Do not round the pieces.

## Output

Three columns: `product_name`, `sale_year` (the calendar year as an integer), and `total_amount`. One row for each product and year that is reported. Rows come in ascending order of `product_name`, then of `sale_year`. Each pair of product and year appears once.
