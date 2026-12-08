## Count every substring

Take each start position in turn. Extend the end one letter at a time, keeping how many times each letter has appeared so far. The variance of that substring is the largest count minus the smallest count among the letters that appear. Keep the largest value seen.

There are about n²/2 substrings, and each one looks at up to 26 counts. That is O(n² · 26) time and O(26) space. It is correct, but it is too slow for 10,000 letters.

## Best run for each pair of letters

Fix two letters, `x` and `y`. Score `x` as +1 and `y` as -1, and read the string once. Letters other than these two add nothing, so skip them. Keep two values as you go:

- the best total of a run that ends here, where a run may start anywhere;
- the best total of a run that ends here and contains a `y`.

A run whose total drops below zero can never help a later run. Starting fresh after it is always at least as good. Each time a `y` is read, the run that ends there contains a `y`, so the second value is set from the first.

Take `xyxxyz` with the pair `x`, `y`:

| Position | Letter | Best run ending here | Best run ending here with a y | Best so far |
|---|---|---|---|---|
| 0 | x | 1 | none yet | 0 |
| 1 | y | 0 | 0 (`xy`) | 0 |
| 2 | x | 1 | 1 (`xyx`) | 1 |
| 3 | x | 2 | 2 (`xyxx`) | 2 |
| 4 | y | 1 | 1 (`xyxxy`) | 2 |

For this pair the answer is 2, from `xyxx`. Do this for every ordered pair of different letters and keep the largest value. There are at most 26 × 25 pairs and each pass is O(n), so the total is O(26² · n) time and O(1) space. Since 26 is the size of the alphabet, that is linear in the length of the string.
