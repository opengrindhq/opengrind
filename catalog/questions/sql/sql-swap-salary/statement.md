A crew rota lists each crew member and the shift they hold. Each row of `crew_rota` is one member. `shift_slot` is usually `early` or `late`, and it is NULL when no shift has been set yet. A few rows may hold a value typed some other way, such as `Off`.

Return every row of `crew_rota` as it would look once the shifts are swapped: `early` becomes `late` and `late` becomes `early`. Every other value is returned exactly as stored, including NULL and values such as `Off`. Each member's new shift depends only on that member's own row.

Keep every row, even when the table has one row, holds only one kind of shift, or is empty. Do not change the table itself. The answer is the swapped copy.

## Output

Three columns: `crew_id`, `member_name`, `shift_slot`. One row for each crew member, with `shift_slot` holding the swapped value. The rows come in ascending order of `crew_id`. `crew_id` is unique, so this order is fixed.
