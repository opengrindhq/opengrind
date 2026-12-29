You have a list of file conversion tools. Tool `i` lists some file formats in `tools[i]`, and can convert a file between any two of them, in either direction.

Tools can be chained: the output of one is the input of the next.

<figure data-figure="question"></figure>

Return the fewest tools that convert a file from `source` to `target`, as a list of their indices in the order they are used. Indices start at 0.

- If `source` and `target` are the same format, return an empty list.
- If several answers use the fewest tools, any one of them is accepted.

## Constraints

- `1 <= tools.length <= 10^4`
- Each tool lists 1 to 20 formats. A format may be listed more than once.
- Each format is a name of 1 to 10 letters or digits.
- `target` can always be reached from `source`.
