There are `m` candy types, numbered 1 to `m`. Each candy type gets a cost, and the costs form a permutation of 1 to `m`: every cost from 1 to `m` is used exactly once.

You are given `n` triples `[L, R, X]`. A triple means that `X` pieces of every candy from number `L` to number `R`, inclusive, are bought. Several triples can cover the same candy, and each purchase counts on its own.

The total cost is the sum, over every purchase, of the cost of the candy bought. Choose the costs so that this total is as small as possible. Among all cost assignments with the smallest total, return the lexicographically smallest one, comparing `answer[0]`, then `answer[1]`, and so on.

Return `answer`, a list of `m` integers, where `answer[i]` is the cost of candy number `i + 1`.

## Constraints

- `1 <= m <= 10^5`
- `1 <= n <= 10^5`, the number of triples
- `1 <= L <= R <= m` for every triple
- `1 <= X <= 10^4` for every triple
