A choir keeps two tables. Each row of `choir_singers` is one singer. `full_name` is the singer's name and is never NULL. Two singers can have the same name.

Each row of `singer_addresses` is one address on file. `singer_id` says which singer lives there. A singer has at most one address row. A singer with no address on file has no row in `singer_addresses`. An address row can have a `singer_id` that matches no singer, or a NULL `singer_id` when the address is not linked to anyone. `town` and `state_code` are never NULL in this table.

Return the name of every singer, with the `town` and `state_code` of their address. A singer with no address on file must still appear, with NULL in `town` and `state_code`. An address that is not linked to any singer must not appear at all.

## Output

Three columns: `full_name`, `town`, `state_code`. One row for each singer, and no row for an address that has no singer. The rows can come in any order.
