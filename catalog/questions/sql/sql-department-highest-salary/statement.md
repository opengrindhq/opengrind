A clinic has wards. Each row of `wards` is one ward. Each row of `nurses` is one nurse, with the `ward_id` of the ward they work on and their `weekly_pay`. Neither table has NULL in any column. A ward can have no nurses at all, and a ward can have just one nurse.

For each ward that has at least one nurse, find the highest `weekly_pay` among the nurses of that ward. Return the ward's `ward_name`, and the `full_name` and `weekly_pay` of every nurse in that ward who is paid that top amount. If two or more nurses in a ward share the top amount, return all of them. Wards with no nurses are not returned. Pay is returned exactly as stored, without rounding.

## Output

Three columns: `ward_name`, `full_name`, `weekly_pay`. One row for each nurse paid the top pay of their ward. The rows can come in any order.
