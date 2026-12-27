You have an address book, a list of stored addresses. Each address has four fields in this order: street number, street name, city and state. Every stored field is a non-empty string.

You also get one query with the same four fields. A query field may be an empty string. It is then a wildcard, and it accepts any stored value in that position. A query field that is not empty must equal the stored field exactly.

Return true if at least one stored address matches the query in all four fields, and false otherwise.

<figure data-figure="question"></figure>

## Constraints

- `1 <= addresses.length <= 10^5`
- Each address and the query have exactly four fields, in the order number, street name, city, state.
- Each field is a string of at most 50 characters, the street number too.
- Comparison is exact: case and spaces matter.
- The same address may be stored more than once.
