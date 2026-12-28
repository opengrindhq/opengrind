You are given a string `num` made only of digits, and an integer `k`.

In one move you can swap two digits that sit next to each other. You can make at most `k` moves.

<figure data-figure="question"></figure>

Return the smallest string you can reach. Every reachable string has the same length as `num`, so the smallest string is also the smallest number. The result may start with zeros, and they stay in the answer.

## Constraints

- `1 <= num.length <= 3 * 10^4`
- `num` contains only digits.
- `1 <= k <= 10^9`
