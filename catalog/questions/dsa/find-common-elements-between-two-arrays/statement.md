You get two lists, `nums1` of length `n` and `nums2` of length `m`. Count two things:

- `answer1` is the number of positions `i` in `nums1` whose value also appears somewhere in `nums2`.
- `answer2` is the number of positions `j` in `nums2` whose value also appears somewhere in `nums1`.

Return `[answer1, answer2]`. Every position counts on its own, so a value that repeats adds once for each copy.

## Constraints

- `1 <= n, m <= 100`
- `1 <= nums1[i], nums2[i] <= 100`
