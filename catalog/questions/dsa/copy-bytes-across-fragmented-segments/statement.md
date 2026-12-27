You are given two lists of segment sizes, `src` and `dst`. Source segment `i` holds `src[i]` bytes of data. Destination segment `j` has room for `dst[j]` bytes.

Copy the bytes in order. Take every byte of `src[0]` before any byte of `src[1]`, and so on. Fill `dst[0]` completely before you put anything in `dst[1]`, and so on. One source segment may be split over several destination segments, and one destination segment may take bytes from several source segments.

<figure data-figure="question"></figure>

Stop when the source has no bytes left or the destination has no room left. A segment of size 0 holds nothing, so skip it.

Return the number of bytes copied.

## Constraints

- `1 <= src.length <= 10^5`
- `1 <= dst.length <= 10^5`
- `0 <= src[i] <= 10^4`
- `0 <= dst[j] <= 10^4`
