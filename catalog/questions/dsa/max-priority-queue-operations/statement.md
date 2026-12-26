You run a list of operations on a max priority queue, which starts empty. They come as two lists of the same length, `kinds` and `values`. Operation `i` is `kinds[i]` with `values[i]`.

- If `kinds[i]` is `1`, it is a push: add `values[i]` to the queue. The same value can be added more than once, and each copy counts.
- If `kinds[i]` is `2`, it is a pop: remove the largest value in the queue and report it. If several copies are the largest, remove one of them. If the queue is empty, report `-1`. Ignore `values[i]`.

Return what the pops reported, in order. If there are no pops, return an empty list.

The picture below shows the operations of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= kinds.length == values.length <= 10^5`
- Each `kinds[i]` is `1` or `2`.
- For a push, `0 <= values[i] <= 10^9`. For a pop, `values[i]` is `0`.
