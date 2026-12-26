You have a list `arr` of positive integers, in any order. Values may repeat. You may make two kinds of change, as often as you like:

- lower any value to a smaller positive integer;
- reorder the values in any way.

You can't raise a value, add one or remove one.

After the changes, the first value must be 1, and any two neighbouring values may differ by at most 1.

Return the largest value such a list can hold.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^9`
