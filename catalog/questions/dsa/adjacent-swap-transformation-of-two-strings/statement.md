You are given two strings, `source` and `target`. One move swaps two letters of `source` that sit next to each other. Can you turn `source` into `target` this way?

<figure data-figure="question"></figure>

Return the list of strings `source` goes through. The list starts with `source`, gains the new string after each swap, and ends with `target`. Each string must differ from the one before it by exactly one swap, so swapping two equal letters doesn't count.

- If `target` can't be reached, return an empty list. The two strings may have different lengths.
- If the two strings already match, return a list holding only `source`.

Any valid list is accepted. It doesn't have to be the shortest.

## Constraints

- `0 <= len(source) <= 50`
- `0 <= len(target) <= 50`
- Both strings use only lowercase English letters.
