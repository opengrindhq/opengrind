You are given two lists of equal length. Entry `i` pairs the string `keys[i]` with the integer `values[i]`.

<figure data-figure="question"></figure>

For each distinct string, add up all the integers paired with it. Return the strings whose final total is not zero, sorted in ascending order by character code. A string appears once in the result even if it appears many times in the input. A string whose total is zero is left out, even if some of its integers are not zero. The result can be empty.

Two strings are the same only if they match exactly, including spaces.

## Constraints

- `1 <= keys.length <= 10^5`
- `values.length` equals `keys.length`
- Each key has at most 10 characters. Keys may contain spaces and non-ASCII letters, but every character has a code of at most U+FFFF (no emoji or other characters beyond that).
- `-10^9 <= values[i] <= 10^9`
- A total can reach 10^14 in size, so use 64-bit integers.
