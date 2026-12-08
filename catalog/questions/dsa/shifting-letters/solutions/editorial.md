## Shift every prefix in turn

The simplest reading is literal. For each index `i`, move letters `0` through `i` by `shifts[i]`, one letter at a time, and carry on with the string you get. That is correct. But for 100,000 letters it means about 5 billion letter moves: O(n²) time.

## Add the shifts from the end

Look at one letter, say position `j`. Operation `i` moves it only when `j <= i`. So letter `j` is moved by every shift from index `j` to the end, and by none before it.

That gives a plan. Walk from the last letter back to the first, keeping one running total. At each position, add that index's shift to the total, reduce the total modulo 26, and move the letter by the total. Reducing matters: 26 steps bring a letter back to itself, and the total can otherwise grow past what a 32-bit integer holds.

On `s = "dog"` with `shifts = [2, 1, 4]`:

| Index | Shift | Running total | Letter | Result |
|---|---|---|---|---|
| 2 | 4 | 4 | g | k |
| 1 | 1 | 5 | o | t |
| 0 | 2 | 7 | d | k |

The answer is `ktk`. Each letter is visited once, so this is O(n) time, with O(1) extra space beyond the output.
