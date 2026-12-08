You are given a binary string `s`. Each character is one train car: `1` means the car holds illegal goods, and `0` means it does not.

You want every car with illegal goods removed. You may repeat any of these moves as often as you like:

- Remove the car at the left end. This takes 1 unit of time.
- Remove the car at the right end. This takes 1 unit of time.
- Remove any car from the middle of the train, wherever it stands. This takes 2 units of time.

Return the least total time needed to remove every car that holds illegal goods. Clean cars may be removed as well if that helps. A train with no cars holding illegal goods needs no time at all.

## Constraints

- `1 <= s.length <= 2 * 10^5`
- `s` only contains the characters `0` and `1`.
