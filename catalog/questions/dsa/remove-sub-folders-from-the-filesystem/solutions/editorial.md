## Sort and filter by prefix

A folder path `A` is a subfolder of `B` if and only if `A` begins with `B` followed immediately by `'/'`. If we sort the folders lexicographically:
- In ASCII, `'/'` (value 47) precedes all lowercase English letters (values 97 to 122).
- Consequently, any subfolder of `B` (which begins with `B + "/"`) will sort after `B` and before any path that shares `B` as a name prefix (such as `B + "x"`).
- All direct and indirect subfolders of `B` form a contiguous block immediately following `B` in the sorted list.

This property enables a simple linear scan after sorting:
1. Sort `folder` alphabetically.
2. Initialize an empty result list `res`.
3. For each path `f` in sorted order:
   - If `res` is empty, or `f` does not start with `res[-1] + "/"`, then `f` is an independent root folder. Append `f` to `res`.
   - If `f` does start with `res[-1] + "/"`, then `f` is a subfolder of the most recently accepted folder, so skip it.

### Walkthrough

Consider `folder = ["/docs", "/docs/work", "/photos", "/photos/2026/summer"]`:

1. Sorted list: `["/docs", "/docs/work", "/photos", "/photos/2026/summer"]`.
2. First path `"/docs"`: `res` is empty, so add `"/docs"`. `res = ["/docs"]`.
3. Second path `"/docs/work"`: Starts with `"/docs/"`, which matches `res[-1] + "/"`. Skip it.
4. Third path `"/photos"`: Does not start with `"/docs/"`. Add `"/photos"`. `res = ["/docs", "/photos"]`.
5. Fourth path `"/photos/2026/summer"`: Starts with `"/photos/"`. Skip it.

The final result is `["/docs", "/photos"]`.

### Complexity

- **Time:** `O(n * L log n)`, where `n` is the number of folders and `L` is the maximum path length. Sorting `n` strings of length up to `L` takes `O(n * L log n)` time. The subsequent scan checks string prefixes in `O(n * L)` time.
- **Space:** `O(n * L)` to store the sorted array and the result list.
