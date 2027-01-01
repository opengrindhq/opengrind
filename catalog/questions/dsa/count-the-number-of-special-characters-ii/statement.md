You are given a string `word` of English letters. Each letter may appear many times, in lowercase, as a capital, or both.

A letter is special when both are true:

- `word` has it in lowercase and as a capital.
- Every lowercase copy of it comes before every capital copy of it.

<figure data-figure="question"></figure>

Return the number of special letters. A letter counts once, however many copies it has. If no letter is special, return `0`.

## Constraints

- `1 <= word.length <= 2 * 10^5`
- Every character of `word` is an English letter, lowercase or capital.
