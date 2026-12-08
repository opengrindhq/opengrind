## Compare every pair

Two dominoes match when they hold the same two numbers, in either order. So the simplest method checks every pair of positions `i < j` and tests for a match, turning the second domino in the check. That is correct. With 40,000 dominoes there are about 800 million pairs to look at, so this is O(n²) time and O(1) space.

## Count each form

Turning a domino does not change which dominoes it matches. So write every domino with its smaller number first. Now matching dominoes share the same written form, and the question becomes counting equal keys.

Walk the list once. For each domino, every earlier domino with the same form makes a new pair with it. Add how many there were to the answer, then count this domino as seen. Each pair is counted exactly once, when its later domino arrives.

On the second example, `[[1, 9], [9, 1], [1, 9], [2, 3]]`:

| Position | Domino | Form | Seen before | Pairs added | Answer so far |
|---|---|---|---|---|---|
| 0 | [1, 9] | 1-9 | 0 | 0 | 0 |
| 1 | [9, 1] | 1-9 | 1 | 1 | 1 |
| 2 | [1, 9] | 1-9 | 2 | 2 | 3 |
| 3 | [2, 3] | 2-3 | 0 | 0 | 3 |

The answer is 3. There are only 45 possible forms, so the counts fit in a small table whatever the list length. The work is one pass over the list: O(n) time and O(1) space.
