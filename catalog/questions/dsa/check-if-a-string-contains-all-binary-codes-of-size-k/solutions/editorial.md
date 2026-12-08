## Search for each code in turn

There are 2 to the power k codes of length k. Build each one as a string, and check whether it appears in `s`. As soon as one does not, the answer is false. This is correct, and it reads the statement directly, but it searches the string again for every code.

## Collect every window as text

Cut `s` into every piece k characters long, put the pieces in a set, and compare the size of the set with 2 to the power k. This is correct and short. Each window is copied into a new string, so the time is O(n · k) and the space is O(min(n, 2^k) · k).

## Rolling bitmask of the last k bits

A window of k bits can be kept as one integer. Read the string left to right and keep a number `code`. Each new character shifts `code` one bit left, adds the new bit at the bottom, and clears everything above the k lowest bits with a mask. Once at least k characters have been read, `code` is the window that ends at the current character.

Keep an array of 2 to the power k flags. Mark each `code` as seen the first time it appears, and count the marks. When the count reaches 2 to the power k, every code has appeared.

Here is the walk on the second example, `s = "0001110100"` with k = 3:

| Window | Characters | Code | New? | Codes found |
|---|---|---|---|---|
| 1 | 000 | 000 | yes | 1 |
| 2 | 001 | 001 | yes | 2 |
| 3 | 011 | 011 | yes | 3 |
| 4 | 111 | 111 | yes | 4 |
| 5 | 110 | 110 | yes | 5 |
| 6 | 101 | 101 | yes | 6 |
| 7 | 010 | 010 | yes | 7 |
| 8 | 100 | 100 | yes | 8 |

Eight codes from eight codes, so the answer is true. The time is O(n) for the string and O(2 to the power k) for the array, and the space is O(2 to the power k). With k at most 20, the array has about a million slots, which is small.
