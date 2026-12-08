A teacher is writing a test of `n` true/false questions. Her answer key is a string `answer_key` of length `n`, where `answer_key[i]` is `T` for true or `F` for false, the correct answer to question `i`.

She wants a long run of identical answers in the key, because a long run is confusing to students. She may change the answer to any question, to `T` or to `F`, at most `k` times in total. Each change alters one question.

Return the length of the longest run of identical answers that can be made after at most `k` changes.

## Constraints

- `1 <= n <= 5 * 10^4`, where `n` is the length of `answer_key`
- `1 <= k <= n`
- `answer_key` contains only the letters `T` and `F`.
