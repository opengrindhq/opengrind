A string holds a code for a message. Read the code from left to right to recover the letters.

A letter code is either a single digit from 1 to 9, which stands for the letters A to I, or a number from 10 to 26 followed by `#`, which stands for the letters J to Z. So `1` is A, `9` is I, `10#` is J and `26#` is Z.

A letter code may be followed by a repeat marker `[k]`, where `k` is a whole number. The letter just before the marker appears `k` times in the message. A letter code with no marker appears once. A marker only ever applies to the letter code directly before it.

Return a list of 26 integers. Element 0 is how many times A appears in the message, element 1 is how many times B appears, and so on up to element 25 for Z. Do not build the message itself, because it can be far too long to hold in memory.

## Constraints

- `1 <= len(s) <= 10^5`
- `s` is a valid code: it contains only digits, `#`, `[` and `]`.
- Every repeat count `k` is between 1 and 10^9.
- Each count in the answer fits in a 64-bit integer.
