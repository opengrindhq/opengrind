You are given a list `arr` of `n` non-empty strings, each made of lowercase letters.

For each string `arr[i]`, find the shortest substring of `arr[i]` that no other string in `arr` contains. A substring is a run of letters taken from one string with nothing skipped. If several such substrings have the same shortest length, choose the one that comes first in alphabetical order. A string equal to `arr[i]` elsewhere in the list counts as another string. If `arr[i]` has no such substring, its answer is an empty string.

Return a list of `n` answers, one for each string in `arr`, in the same order.

## Constraints

- `2 <= n <= 100`
- `1 <= arr[i].length <= 20`
- Each `arr[i]` contains only lowercase English letters.
