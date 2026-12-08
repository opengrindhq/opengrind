You have an address book, a list of stored addresses. Each address has four fields in this order: street number, street name, city, and state. Every stored field is a non-empty string.

You also get one query address with the same four fields. A query field that is an empty string is null, and matches any stored value in that position. A query field that is not empty must equal the stored field exactly.

Return true if at least one stored address matches every non-null field of the query, and false otherwise.

## Constraints

- `1 <= addresses.length <= 10^5`
- Each address and the query have exactly four fields, in the order number, street name, city, state.
- Each field is at most 50 characters.
- Comparison is exact: case and spaces matter.
