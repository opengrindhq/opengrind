## Expand the whole string up front

Build the full uncompressed string in the constructor, repeating each letter as many times as its count says. next returns the letter at the current position, and hasNext checks that the position is still inside the string. The logic is simple and correct, but a count of one billion means one billion characters. Time and memory grow with the uncompressed length, which can reach about 10^12 in total, so this only works for small counts.

## Keep letter and count pairs, walk them with an index (optimal)

Read the string once into a list of pairs: each letter and its count. Keep the index of the current pair. next takes one copy from that pair and moves on to the next pair once it is empty. hasNext first skips empty pairs, then reports whether the index is still inside the list.

Walking the first example, `m3k1`:

| Call | Pairs left | Returns |
|---|---|---|
| start | (m, 3), (k, 1) | |
| next | (m, 2), (k, 1) | m |
| next | (m, 1), (k, 1) | m |
| next | (m, 0), (k, 1) | m |
| next | (k, 0) | k |
| hasNext | | false |
| next | | a space |

The constructor reads the string in O(n) time, where n is its length. Each call is O(1) amortized, since the index only moves forward. The space is O(n), the size of the input, whatever the counts are.
