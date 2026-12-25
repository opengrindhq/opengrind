You are given a list of queries. Each query is a string of exactly three characters: a sign, a floor digit and a room letter.

The sign is `+` or `-`. The floor digit is from `0` to `9`, and the room letter is from `A` to `Z`. Together they name one room. For example, `+3E` names room E on floor 3.

Every room starts free. A `+` query books its room and earns one coin. A `-` query frees its room and earns nothing. The queries are always valid: a room is only booked while it is free, and only freed while it is booked.

Return the total number of coins earned over all the queries.

<figure data-figure="question"></figure>

## Constraints

- `1 <= queries.length <= 10^5`
- Each query is exactly three characters: `+` or `-`, then a digit from `0` to `9`, then a letter from `A` to `Z`.
- The sequence of queries is valid, as described above.
