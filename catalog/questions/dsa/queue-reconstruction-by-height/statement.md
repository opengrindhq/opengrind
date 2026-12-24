A line of people stood in a queue, but their order was lost. Each person is described by a pair `[h, k]`:

- `h` is the person's height.
- `k` is how many people in front of them are at least as tall as they are. An equal height counts.

You are given all the pairs in `people`, in no particular order. Return the pairs in the order of the queue, with the person at the front first.

The input always describes a real queue, and only one order fits it.

<figure data-figure="question"></figure>

## Constraints

- `1 <= people.length <= 2000`
- `0 <= h <= 10^6`
- `0 <= k < people.length`
- The input describes exactly one valid queue.
