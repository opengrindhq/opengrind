You are given two lists of segment sizes, `src` and `dst`. Segment `src[i]` holds `src[i]` bytes of data, and segment `dst[j]` has room for `dst[j]` bytes.

Copy bytes from the source segments into the destination segments in order. Take bytes from `src[0]` first, then `src[1]`, and so on. Fill `dst[0]` first, then `dst[1]`, and so on. Stop as soon as either the source has no bytes left or the destination has no room left. A segment of size 0 holds nothing.

Return the number of bytes copied.

## Constraints

- `1 <= src.length <= 10^5`
- `1 <= dst.length <= 10^5`
- `0 <= src[i] <= 10^4`
- `0 <= dst[j] <= 10^4`
