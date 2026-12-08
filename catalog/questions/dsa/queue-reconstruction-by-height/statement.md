A line of people stands in a queue, but their order was lost. Each person is described by `[h, k]`:

- `h` is the person's height.
- `k` is how many people standing in front of them are at least as tall as they are.

You are given the descriptions of all the people, in no particular order. Rebuild the queue and return it as a list of `[h, k]` pairs, with the person at the front first. The input always describes a queue that can really exist, and only one queue fits it.

## Constraints

- `1 <= people.length <= 2000`
- `0 <= h <= 10^6`
- `0 <= k < people.length`
- The input describes at least one valid queue.
