You get two lists of closed ranges of whole numbers. A range `[start, end]` holds every whole number from `start` to `end`, both ends included, with `start < end`.

Within one list, the ranges are in order from left to right, and each range ends before the next one starts. Either list can be empty, but not both.

The picture shows the lists of the fourth example on one number line.

<figure data-figure="question"></figure>

The shared part of two ranges is all the numbers they both hold. For example, `[1, 3]` and `[2, 4]` share `[2, 3]`. Ranges that meet at a single number share it: `[1, 5]` and `[5, 9]` share `[5, 5]`.

Take every pair of one range from each list. Return each shared part that is not empty, as a list of `[start, end]` pairs from left to right. If nothing is shared, return an empty list.

## Constraints

- `0 <= first_list.length, second_list.length <= 1000`
- `first_list.length + second_list.length >= 1`
- `0 <= start < end <= 10^9` for every range in both lists
- Within each list, each range ends before the next one starts.
