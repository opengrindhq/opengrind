Two lists each hold closed ranges of whole numbers. A range is a pair `[start, end]` with `start < end`. A closed range `[a, b]` holds every whole number `x` with `a <= x <= b`.

Within one list, the ranges are in order from left to right, and each range ends before the next one starts.

The shared part of two ranges is the set of numbers that both hold. It is either empty or another closed range. For example, `[1, 3]` and `[2, 4]` share `[2, 3]`. Ranges that meet at a single number still share it: `[1, 5]` and `[5, 9]` share `[5, 5]`.

Return every shared part that is not empty, from left to right, as a list of `[start, end]` pairs.

## Constraints

- `0 <= first_list.length, second_list.length <= 1000`
- `first_list.length + second_list.length >= 1`
- `0 <= start < end <= 10^9` for every range in both lists
- Within each list, each range ends before the next one starts.
