## Try piece counts one at a time

Walk from the right, keeping a limit: the smallest value the element on its right ends up with. A value that is already at most the limit stays whole. A bigger value `x` has to be cut into pieces that each fit under the limit. Try 1 piece, then 2, then 3, and so on, until the largest piece `ceil(x / k)` fits. That costs `k - 1` operations. The smallest piece, `x // k`, becomes the new limit.

This is correct, but one number can need `x / limit` tries. With a limit of 1 and a value near a billion, that is a billion tries. The time is O(n × max value) in the worst case, and the space is O(1).

## Split from the right with a ceiling

The same walk, without the search. A bigger value `x` needs exactly `parts = ceil(x / limit)` pieces, the fewest that fit. Cutting it as evenly as possible makes its smallest piece `x // parts`, which is the largest a piece can be while still fitting. That smallest piece is the new limit.

On `[10, 4, 7]`:

| Element | Limit before | What happens | Operations so far | Limit after |
|---|---|---|---|---|
| 7 | none | starts the walk | 0 | 7 |
| 4 | 7 | 4 fits under 7 | 0 | 4 |
| 10 | 4 | ceil(10 / 4) = 3 pieces: 3, 3, 4 | 2 | 3 |

The answer is 2, and the array becomes 3, 3, 4, 4, 7. The time is O(n) and the space is O(1).
