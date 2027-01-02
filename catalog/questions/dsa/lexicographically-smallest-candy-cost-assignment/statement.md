There are `m` candy types, numbered from 1 to `m`. You set their costs. Each cost from 1 to `m` is used exactly once, so no two candies cost the same.

You are given a list `triples`. Each triple `[L, R, X]` buys `X` pieces of every candy from `L` to `R`, both included. Several triples can cover the same candy, and then their pieces add up. A candy that no triple covers is never bought, but it still gets a cost.

The total is the sum of the costs of all the pieces bought. Choose the costs that make the total as small as possible.

Return a list `answer` of `m` integers, where `answer[i]` is the cost of candy `i + 1`. If several choices give the smallest total, return the lexicographically smallest one: the one with the smaller number at the first place where they differ.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m <= 10^5`
- `1 <= triples.length <= 10^5`
- `1 <= L <= R <= m` for every triple
- `1 <= X <= 10^4` for every triple
