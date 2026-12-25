You are given an array of strings `arr` and an integer `k`. A string is distinct when it appears exactly once in `arr`.

Go through `arr` in order and number the distinct strings 1, 2, 3 and so on. Return the one with number `k`.

<figure data-figure="question"></figure>

If there are fewer than `k` distinct strings, return the empty string `""`.

## Constraints

- `1 <= k <= arr.length <= 1000`
- `1 <= arr[i].length <= 5`
- `arr[i]` contains only lowercase English letters.
