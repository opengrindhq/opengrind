## Pattern

Lexicographical sorting followed by prefix comparison to prune hierarchical subsets.

## Key insight

When paths are sorted alphabetically, any subfolder of a directory comes after that directory and before unrelated folders because the slash character sorts before letters in ASCII. Consequently, comparing each folder only against the last accepted root using a trailing slash check is sufficient to eliminate all subfolders in a single pass.

## Questions that lead there

1. How do you distinguish between a subfolder and a completely different folder that happens to share a common prefix (e.g., `/p/q` vs `/pa`)?
2. If the folder list is sorted lexicographically, where do all the subfolders of a directory appear relative to that directory?
3. Do you need to compare against all previously kept folders, or only the most recently kept one?

## Traps

- **Prefix match without trailing slash.** Checking if path starts with parent without a trailing slash removes distinct folders that share prefixes. Run `prefix-share-trap`.
- **Unsorted input order.** Subfolders appearing before parents in the input must be ordered before filtering. Run `subfolder-first-trap`.
- **Comparing with the neighbour.** Check each path against the last folder kept, not the path just before it, or a second subfolder survives. Run `siblings-under-root`.

## Prerequisites

- String prefix checking.
- Lexicographical sorting and ASCII character order.
