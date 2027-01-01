Count the sequences of `length` elements that follow these rules.

- Every element is one of `values` different integers. Any of them may repeat.
- The first element can be any of them.
- Exactly `changes` of the later elements differ from the element just before them. Every other later element equals the element just before it.

<figure data-figure="question"></figure>

Return how many such sequences there are, modulo 998244353. If no sequence fits, return 0.

## Constraints

- `1 <= length <= 10^5`
- `1 <= values <= 10^9`
- `0 <= changes <= 10^5`
