A teacher has the answer key of a true/false test. It is a string `answer_key`, where `answer_key[i]` is `T` if the answer to question `i` is true, and `F` if it is false.

She may change at most `k` of the answers, each from `T` to `F` or from `F` to `T`. She wants a long run of the same answer in a row, because that confuses students.

Return the length of the longest run of identical answers she can make. It can be a run of `T`s or a run of `F`s.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 5 * 10^4`, where `n` is the length of `answer_key`
- `1 <= k <= n`
- `answer_key` contains only the letters `T` and `F`.
