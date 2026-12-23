A studio has an internal phone line. Each row of `intercom_calls` is one call: `dialled_by` is the staff member who dialled, `reached` is the staff member who was called, and `seconds` is how long it lasted. No column is ever NULL, and nobody dials themselves.

Two staff members are one pair, whichever of them dialled. A call from Ana to Ben and a call from Ben to Ana both belong to the pair of Ana and Ben.

For each pair with at least one call, return the two names, the number of calls between them and the total of their `seconds`.

## Output

Four columns, in this order: `person_a`, `person_b`, `call_count` and `total_seconds`.

- `person_a` is the pair's name that comes first in SQLite's default text order, which is case-sensitive. `person_b` is the other name.
- Order the rows by `person_a`, then `person_b`, both ascending.
