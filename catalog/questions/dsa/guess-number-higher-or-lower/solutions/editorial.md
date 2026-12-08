## Try every number in order

Guess 1, then 2, then 3, and so on, until the reply is 0. This is always correct, and it takes O(n) guesses and O(1) space. It is far too slow at the largest size, where n is about two billion.

## Guess the middle of the range

Keep a low and a high bound, starting at 1 and n. Guess the middle of the range. A reply of -1 means the guess is too high, so the secret must be below it, and the high bound moves just below the guess. A reply of 1 means the guess is too low, so the low bound moves just above it. Either way, half of the numbers still possible are gone. Stop when the reply is 0.

Take the first example, where n is 12 and the secret is 5. The middle of 1 to 12 is 6. The reply is -1, so the high bound becomes 5. The middle of 1 to 5 is 3, which gets a reply of 1, so the low bound becomes 4. The middle of 4 to 5 is 4, another reply of 1, so the low bound becomes 5. The middle of 5 to 5 is 5, and the reply is 0. That is four guesses.

The range halves each time, so at most about 31 guesses are needed for n up to 2^31 - 1. That is O(log n) time and O(1) space. In 32-bit languages, compute the middle as low plus half the difference, so the sum never overflows.
