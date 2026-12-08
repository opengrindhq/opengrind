A gene is a string of eight letters, and each letter is one of `A`, `C`, `G` or `T`. A mutation changes exactly one letter of a gene.

You are given a `start_gene`, an `end_gene`, and a `bank` of valid genes. Every gene along the way must be in the bank, and that includes the `end_gene` when the two genes differ. The `start_gene` does not have to be in the bank.

Return the fewest mutations that turn `start_gene` into `end_gene`, or `-1` if that can't be done. If the two genes are the same, the answer is `0`, whether or not they are in the bank.

## Constraints

- `0 <= bank.length <= 10`
- `start_gene`, `end_gene` and every entry of `bank` are eight letters long.
- Every letter is one of `A`, `C`, `G` or `T`.
