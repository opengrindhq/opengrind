Build a file system in which every path holds one number.

A path is one or more names with a `/` before each, such as `/us/ny`. Its **parent** is the path without its last name. The parent of `/us/ny` is `/us`, and the parent of `/us` is the root, `/`. The root always exists, and no call creates or reads it.

Implement the class `FileSystem`:

- `FileSystem()` creates a file system with only the root.
- `create_path(path, value)` creates `path` holding `value` and returns `true`. If `path` already exists, or its parent does not, it returns `false` and changes nothing.
- `get(path)` returns the value `path` holds, or `-1` if `path` does not exist.

<figure data-figure="question"></figure>

## Constraints

- `2 <= path.length <= 100`
- every path starts with `/`, does not end with `/`, and has names made of one or more lowercase English letters
- `1 <= value <= 10^9`
- at most `10^4` calls are made to `create_path` and `get` in total
