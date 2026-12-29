Two mice share `n` cheeses. Cheese `i` is worth `reward1[i]` points if the first mouse eats it, and `reward2[i]` points if the second mouse eats it.

Each cheese is eaten by exactly one mouse. The first mouse must eat exactly `k` cheeses, and the second mouse eats all the rest.

<figure data-figure="question"></figure>

Return the most points the two mice can get together. When `k` is `0` or `n`, one mouse eats everything.

## Constraints

- `1 <= n == reward1.length == reward2.length <= 100000`
- `1 <= reward1[i], reward2[i] <= 1000`
- `0 <= k <= n`
