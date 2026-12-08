## Grow the answers one character at a time

Start with a list holding one empty string. Go through the characters of `s` from left to right, and rebuild the list at each step:

- A letter takes every answer so far and makes two copies of it, one with the letter in lower case and one with it in upper case.
- A digit takes every answer so far and adds the digit to each one unchanged.

When the walk ends, the list holds every case pattern of `s`, with no repeats. Each letter doubles the list and each digit keeps its size, so with L letters there are 2^L answers, each of length n. That gives O(2^L · n) time and O(2^L · n) space. The limit of 12 characters means at most 4096 answers, which is small.

Walk through the third example, `Q7w`:

| Character | Answers after this step |
|---|---|
| start | `""` |
| `Q` (letter) | `q`, `Q` |
| `7` (digit) | `q7`, `Q7` |
| `w` (letter) | `q7w`, `q7W`, `Q7w`, `Q7W` |

The list has four answers: 2^2 for the two letters.
