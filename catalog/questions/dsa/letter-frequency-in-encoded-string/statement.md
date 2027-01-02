A string `s` is the code for a message made of the letters A to Z. Read it from left to right to recover the letters.

- A digit from `1` to `9` stands for a letter from A to I. So `1` is A and `9` is I.
- A number from `10` to `26` followed by `#` stands for a letter from J to Z. So `10#` is J and `26#` is Z.
- Either kind of code may be followed by a repeat marker `[k]`. Its letter then appears `k` times in total. Without a marker, it appears once.

A marker applies only to the letter code directly before it. The same letter may be coded in several places.

<figure data-figure="question"></figure>

Return a list of 26 integers. Element 0 is how many times A appears in the message, element 1 is how many times B appears, and so on up to element 25 for Z. Do not build the message itself, because it can be far too long to hold in memory.

## Constraints

- `1 <= len(s) <= 10^5`
- `s` is a valid code: it contains only digits, `#`, `[` and `]`.
- Every repeat count `k` is between 1 and 10^9.
- Each count in the answer fits in a 64-bit integer.
