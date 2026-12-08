Build a file system in which every entry is a path that holds one number. Every path starts with `/`, and its names are separated by `/`. The root, `/`, always exists. Every other entry is created by one call and then keeps its value.

Implement the class `FileSystem`:

- `FileSystem()` creates a file system that holds only the root.
- `create_path(path, value)` creates a new entry at `path` holding `value`. It returns `true` when it makes the entry. It returns `false` and changes nothing when `path` already exists, or when the path above it does not exist yet.
- `get(path)` returns the value stored at `path`, or `-1` if `path` does not exist.

The path above `/a/b` is `/a`, and the path above `/a` is the root.

## Constraints

- `2 <= path.length <= 100`
- every path starts with `/`, does not end with `/`, and has names made only of lowercase English letters
- `1 <= value <= 10^9`
- at most `10^4` calls are made to `create_path` and `get` in total
