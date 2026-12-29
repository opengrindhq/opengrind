You are given a binary string `s` that describes a train. Each character is one car: `1` means the car holds illegal goods, and `0` means it is clean.

You want to remove every car that holds illegal goods. You may use these moves as often as you like, in any order:

- Remove the car at the left end of the train. This takes 1 unit of time.
- Remove the car at the right end of the train. This takes 1 unit of time.
- Remove any one car, wherever it stands. This takes 2 units of time.

You may remove clean cars too, at the same prices. The cars that stay don't have to be next to each other.

Return the least total time that removes every `1`. If the train has no `1`, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 2 * 10^5`
- `s` only contains the characters `0` and `1`.
