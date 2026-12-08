## Pattern

Keep one running XOR, update it by one number per query, and turn each running value into its best partner with a fixed mask.

## Key insight

The best `k` is the one that sets every bit below `maximumBit` in the XOR of the current array. For a value `v` below `2^maximumBit`, that is `v` XOR `(2^maximumBit - 1)`. Removing the last number changes the XOR by XOR-ing that number out again, so every query after the first costs one step.

## Questions that lead there

1. For one query, which bits can `k` change? Which bits can it not change?
2. If the XOR of the array is `v`, which `k` makes `v` XOR `k` the largest possible?
3. Write that `k` in binary for `maximumBit = 3` and `v = 6`. What do you get?
4. The next query has the last number removed. How is the new XOR related to the old one?
5. So how many steps does the whole list of answers take?

## Traps

- **Taking the mask from the largest number.** Ask: "Can the chosen partner use bits that no number has?" Let them run `mask-trap`.
- **Removing from the front.** Ask: "Which number does each query remove? Does your running XOR remove the same one?" Let them run `front-trap`.

## Prerequisites

- Bitwise XOR: a number XOR itself is 0, and XOR is order-free.
- Masks made from `1 << b`.
- Prefix-style running values over an array.
