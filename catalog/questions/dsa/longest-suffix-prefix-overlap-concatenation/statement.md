Two strings, `str1` and `str2`, are given. Look at two overlaps.

The first overlap is the longest suffix of `str1` that is also a prefix of `str2`. The second overlap is the longest suffix of `str2` that is also a prefix of `str1`. An overlap may be the whole of the shorter string, and it may have length 0.

If the first overlap is at least as long as the second, return `str1 + str2`. Otherwise return `str2 + str1`.

## Constraints

- `1 <= len(str1) <= 10^5`
- `1 <= len(str2) <= 10^5`
- Both strings use only ASCII characters.
