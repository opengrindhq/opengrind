A studio runs an internal phone line. Each row of `intercom_calls` is one call that one staff member made to another. `dialled_by` is the staff member who dialled, and `reached` is the staff member who was called. Neither column is ever NULL, and nobody dials themselves. A name is always spelled the same way.

Two staff members form a pair. A pair is the same pair whichever of them dialled. So a call from Ana to Ben and a call from Ben to Ana both belong to the pair of Ana and Ben.

For each pair that has at least one call, return the two names, the number of calls between them in either direction, and the total of their `seconds`. In each row, `person_a` is the name that comes first in plain text order, and `person_b` is the other name. Names are compared with the default SQLite text order, which is case-sensitive. Pairs with no calls are not returned.

## Output

Four columns: `person_a`, `person_b`, `call_count`, `total_seconds`. One row for each pair, ordered by `person_a` then `person_b`, both ascending. Each pair appears exactly once, and `person_a` is always the smaller name.
