A lemonade stand sells cups for $5 each. Customers stand in a line, and each one buys one cup and pays with a single bill: a $5, a $10 or a $20. You are given the bills in the order of the line, as the list `bills`.

Serve the customers in that order. A $5 is the exact price. For a bigger bill, you must hand back the difference before you serve the next customer: $5 for a $10, and $15 for a $20.

You start with no money. Change can only be made from the bills earlier customers paid with.

<figure data-figure="question"></figure>

Return `true` if every customer can be given the right change, and `false` if not.

## Constraints

- `1 <= bills.length <= 10^5`
- Each `bills[i]` is `5`, `10` or `20`.
