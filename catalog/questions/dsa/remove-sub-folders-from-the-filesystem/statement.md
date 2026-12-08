You are given a collection of directory path strings `folder`. A folder path `A` is defined as a subfolder of `B` if `A` begins with `B` followed immediately by a slash `'/'`.

A folder's parent need not be in the collection. Remove every folder that is a subfolder of another directory present in the collection, and return the remaining folder paths in any order.

## Constraints

- `1 <= folder.length <= 4 * 10^4`
- `2 <= folder[i].length <= 100`
- `folder[i]` contains only lowercase English letters and `'/'`.
- `folder[i]` is one or more segments, each a `'/'` followed by one or more lowercase letters, so it never ends with `'/'` and has no empty segment such as `//`.
- Each folder name is distinct.
