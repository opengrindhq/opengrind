## Count each string by scanning

For each entry, in array order, count how many times that string appears in the whole array. If the count is exactly one, the entry is distinct, so count it as the next distinct string. When the count reaches k, return that entry. If the loop ends first, return an empty string.

This repeats a full scan for every entry, so with n entries the time is O(n²). The space is O(1). At 1,000 entries that is about a million string comparisons, which is fast enough at the stated limits.

## Count once, then scan in order

Two jobs need two passes. The first pass counts every string in a hash map, so each count is known in constant time. The second pass walks the array from front to back and checks each entry's count. An entry with a count of one is the next distinct string. Stop at the k-th one.

Walking the array in the second pass, rather than the hash map, is what keeps the answer in the order the array lists the strings.

On `["pear", "fig", "pear", "kiwi", "fig", "plum"]` with k equal to 2, the counts are pear 2, fig 2, kiwi 1, plum 1. The walk meets pear (count 2, skip), fig (2, skip), kiwi (1, first distinct), pear (skip), fig (skip), and plum (1, second distinct). Return plum.

Each entry is counted once and checked once, so the time is O(n) and the space is O(n) for the map.
