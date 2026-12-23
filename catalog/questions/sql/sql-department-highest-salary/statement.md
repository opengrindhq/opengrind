A clinic has several wards. Each row of `wards` is one ward. Each row of `nurses` is one nurse: their `full_name`, the `ward_id` of the ward they work on, and their `weekly_pay` in pounds. A nurse's `ward_id` always matches a row of `wards`. A ward can have many nurses, one nurse or none. No column can hold NULL.

Find every nurse who is paid the highest `weekly_pay` in their own ward. If several nurses share that highest pay, return all of them. A ward with no nurses does not appear in the result.

## Output

Three columns, in this order: `ward_name`, `full_name` and `weekly_pay`. One row for each nurse found, with the pay exactly as stored. The rows can come in any order.
