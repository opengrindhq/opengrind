A researcher has published some papers. The list `citations` gives how many times each paper has been cited. The list is sorted from the fewest citations to the most.

The h-index is the largest number `h` such that the researcher has at least `h` papers that each have at least `h` citations.

Return the researcher's h-index. Your algorithm must run in logarithmic time in the length of the list.

## Constraints

- `1 <= citations.length <= 10^5`
- `0 <= citations[i] <= 1000`
- `citations` is sorted in non-decreasing order.
