## Check every triple

Try every three positions, add their values, and keep the sets that sum to zero. Store each set in sorted order, so the same three values found in different places count once. This is correct. But with 3000 values there are about four and a half billion triples, so it is O(n³) time. It is far too slow.

## Sort, then sweep with two pointers

Sort the values first. Now fix one value, `values[i]`, and look for two values after it that sum to the negative of it. Walk two pointers inward from the ends of the rest of the list:

- A sum that is too small means the left value must be bigger, so move the left pointer up.
- A sum that is too large means the right value must be smaller, so move the right pointer down.
- A zero sum is an answer. Record it, then move both pointers past any repeated values.

Skip a fixed value that equals the one before it, since its sets were already found.

Take `[4, -2, -2, 1, 3]`, which sorts to `[-2, -2, 1, 3, 4]`. With the fixed value `-2`, the pointers start at `-2` and `4`. Their sum is `0`, so `[-2, -2, 4]` is recorded. The next pair, `1` and `3`, makes a total of `2` with the fixed value, which is too large, so the right pointer moves down and the pointers meet. The fixed value `1` finds nothing more.

Each fixed value costs one sweep over the values after it, so the time is O(n²). The space is O(1) beyond the answer.
