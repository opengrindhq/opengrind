## Scan for each position

Go through the string one position at a time. At each position, scan the whole string to count how many times that character appears. Report it only if this is its first position and the count is above one. This is correct, but every position costs a full pass over the string. With 100,000 characters that is `O(n^2)` time, about 10 billion steps, which is far too slow. The extra space is `O(1)`.

## Count once, then report

Read the string one character at a time and keep a count for each character. Also keep the characters in the order they first appear. When the pass ends, every count is known. List the characters whose count is above one, in first-appearance order. Each step is constant work, so the whole run takes `O(n)` time. The space is `O(k)` for `k` distinct characters, at most 36 here.

On `banana`, the counts build up like this:

| Position | Character | Count after this step |
|---|---|---|
| 0 | b | 1 |
| 1 | a | 1 |
| 2 | n | 1 |
| 3 | a | 2 |
| 4 | n | 2 |
| 5 | a | 3 |

At the end the counts are b 1, a 3, n 2. Keeping the ones above one, in first-appearance order, gives a 3 and then n 2. The b is left out.
