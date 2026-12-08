Each entry in the input is a pair `[blue, black]`, the number of blue pens and black pens. Its total is `blue + black`.

Return the same pairs in a new order. A pair with a smaller total comes first. If two pairs have the same total, the pair with more blue pens comes first. Two pairs that agree on both numbers are identical, so their order between themselves does not matter.

Return the sorted list of pairs.

## Constraints

- `1 <= pairs.length <= 10^5`
- Each entry has exactly two values, `[blue, black]`
- `0 <= blue, black <= 10^4`
