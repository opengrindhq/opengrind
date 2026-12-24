A gene is a string of eight letters, each one of `A`, `C`, `G` or `T`. A mutation changes exactly one letter.

You are given a `start_gene`, an `end_gene` and a list of genes called `bank`. Every gene a mutation makes, the `end_gene` included, must be in the bank. The `start_gene` doesn't have to be.

<figure data-figure="question"></figure>

Return the fewest mutations that turn `start_gene` into `end_gene`, or `-1` if it can't be done. If the two are the same, return `0`, whatever the bank holds.

## Constraints

- `0 <= bank.length <= 10`
- `start_gene`, `end_gene` and every gene in `bank` have exactly eight letters.
- Every letter is one of `A`, `C`, `G` or `T`.
- The same gene may appear in `bank` more than once.
