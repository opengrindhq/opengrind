You get a list of integers. The numbers are all different, and they go up from left to right.

Look for a position where the number stored there equals the position itself. Positions start at 0. Return the smallest such position. If no position matches, return `-1`.

Checking every position one by one is correct. Can you find the answer faster than that?

## Constraints

- `1 <= arr.length < 10^4`
- `-10^9 <= arr[i] <= 10^9`
- `arr` is sorted in strictly ascending order, so no two values are equal.
