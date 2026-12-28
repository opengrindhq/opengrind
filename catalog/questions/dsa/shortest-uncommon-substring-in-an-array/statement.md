You are given a list `arr` of `n` strings, each made of one or more lowercase letters. A substring is a run of letters taken from one string with nothing skipped.

For each string `arr[i]`, find its shortest substring that no other string in `arr` contains.

- If several substrings of that shortest length qualify, choose the one that comes first in alphabetical order.
- If none qualifies, the answer for `arr[i]` is an empty string.
- The same string may appear more than once in `arr`. Each copy counts as another string.

Return a list of `n` answers, one for each string in `arr`, in the same order.

The picture shows the strings of the first example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100`
- `1 <= arr[i].length <= 20`
- Each `arr[i]` contains only lowercase English letters.
