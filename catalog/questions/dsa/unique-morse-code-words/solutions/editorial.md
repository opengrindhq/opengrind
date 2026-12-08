## Keep a list of codes

Turn each word into its code: look up the code of each letter and join them in order. Add the code to a list, but only if the list doesn't already hold it. The length of the list is the answer.

This is correct. With at most 100 words it runs quickly. But each new code is checked against every code kept so far, so the work grows as O(n² × L) time for n words and codes of length L, and O(n × L) space.

## Keep a set of codes

A set holds each value once. So build each word's code, add it to a set, and return the set's size. Adding a code is a single step on average, so the total work is the total number of letters across all the words: O(total letters) time and space.

On the first example, `words = ["e", "t", "i"]`:

| Word | Code | Already in the set? | Set after the step |
|---|---|---|---|
| e | `.` | no | `{.}` |
| t | `-` | no | `{., -}` |
| i | `..` | no | `{., -, ..}` |

The set has three codes, so the answer is 3. On the second example, `words = ["ee", "e", "ee"]`, the codes are `..`, `.`, `..`. The set ends with two codes, so the answer is 2.
