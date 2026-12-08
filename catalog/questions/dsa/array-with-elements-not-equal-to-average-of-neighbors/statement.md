You are given a list of whole numbers, `nums`, with no number repeated. Rearrange the numbers so that no middle number equals the average of the two numbers beside it.

Formally, for every position `i` from 1 up to the second-to-last position, the average of the number at `i - 1` and the number at `i + 1` must not equal the number at `i`.

Return one arrangement that meets this rule. Many arrangements may be correct, and any correct one is accepted.

## Constraints
- 3 <= `nums.length` <= 10^5
- 0 <= each value in `nums` <= 10^5
- No value appears in `nums` more than once.
