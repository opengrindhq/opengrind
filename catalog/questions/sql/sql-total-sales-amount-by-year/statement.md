Each row of `day_rate_sales` is one sale period. The product in `product_name` was on sale every calendar day from `from_day` to `to_day`, both days included. It earned `daily_price` pounds on each of those days. Dates are text in the form 'YYYY-MM-DD'.

A period can run over one or more year ends, and `to_day` is never before `from_day`. One product can have several periods, with gaps between them, but they never overlap. No column is NULL. The table can be empty.

For each product and calendar year, return the total the product earned on the days of that year. 29 February counts like any other day. Return a year for a product only if one of its periods has a day in that year. Round each total to two decimals, and round nothing before that.

## Output

Three columns: `product_name`, `sale_year` (the calendar year, as an integer) and `total_amount`. One row for each product and year returned, in ascending order of `product_name`, then `sale_year`.
