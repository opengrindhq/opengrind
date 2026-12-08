## Check every pair

Take every pair of positions `i` and `j` with `i` less than `j`, compute `values[i] * x + values[j] * y`, and count the pairs that equal `total`. That is correct and easy to get right, but with 100,000 values there are about 5 billion pairs. It is O(n^2) time and O(1) space.

## Count earlier products in one pass

Fix the later position `j`. The earlier position `i` must satisfy `values[i] * x = total - values[j] * y`, so all that matters about the earlier positions is how many of them have each product `values[i] * x`. Walk from left to right and keep a count of those products.

At each position, first look up how many earlier products equal the value still needed, and add that to the answer. Only then record this position's product `values[j] * x`. Looking up first stops a position from pairing with itself.

Walkthrough on `values = [2, 5, 2, 7]`, `x = 1`, `y = 3`, `total = 8`:

| Position | Value | Needed earlier product | Earlier products seen | Added | Answer |
|---|---|---|---|---|---|
| 0 | 2 | 8 - 6 = 2 | none | 0 | 0 |
| 1 | 5 | 8 - 15 = -7 | 2 | 0 | 0 |
| 2 | 2 | 8 - 6 = 2 | 2, 5 | 1 | 1 |
| 3 | 7 | 8 - 21 = -13 | 2, 5, 2 | 0 | 1 |

The only pair is positions 0 and 2.

The one-pass method does one lookup and one insert per position: O(n) time. The map can hold up to n distinct products, so it uses O(n) space.
