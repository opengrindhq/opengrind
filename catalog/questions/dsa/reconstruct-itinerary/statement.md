You have a set of one-way flight tickets. Each ticket is a pair `[from, to]` of airport codes. The same pair may appear more than once, and each copy is a separate ticket.

Plan a trip that starts at `JFK` and uses every ticket exactly once. Each flight must leave from the airport where the previous one landed.

<figure data-figure="question"></figure>

Return the airports in the order they are visited, beginning with `JFK`. If more than one trip works, return the one that comes first alphabetically: compare the trips airport by airport, and the first difference decides. At least one such trip always exists.

## Constraints

- `1 <= tickets.length <= 300`
- Each ticket has exactly two codes, `from` and `to`.
- Every code is three uppercase English letters.
- `from` and `to` are never the same code.
