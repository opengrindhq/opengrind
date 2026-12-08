You are given two lists of the same length. Entry `i` describes one street lamp: `positions[i]` is the spot where it stands, and `ranges[i]` is how far its light reaches.

Lamp `i` lights every integer spot from `positions[i] - ranges[i]` up to `positions[i] + ranges[i]`, both ends included. Lit spots can be negative.

Return the smallest spot that is lit by the most lamps.

## Constraints

- `1 <= positions.length == ranges.length <= 10^5`
- `0 <= positions[i] <= 10^6`
- `0 <= ranges[i] <= 10^6`
