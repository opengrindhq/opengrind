A doubly linked list holds integers. From head to tail, the values strictly increase up to one largest value, then strictly decrease. A list that only increases, or only decreases, also counts, and so does a single node.

You get the values in that order, from head to tail, as an array `values`.

<figure data-figure="question"></figure>

Return all the values in ascending order. A value can appear twice, once on the way up and once on the way down. Keep both.

## Constraints

- `1 <= values.length <= 5 * 10^4`
- `-10^9 <= values[i] <= 10^9`
