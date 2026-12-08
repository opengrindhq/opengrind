## Pattern

Build a bigger answer from a smaller one. Each step keeps the rule true and doubles the size.

## Key insight

Take the list for n - 1 bits, mirror it, and set the new top bit on the mirrored copy. The two halves meet at values that differ only in the new bit, and the wrap-around pair is the top bit alone against 0. So every neighbour, including the last and first, differs in exactly one bit.

## Questions that lead there

1. Counting up in plain binary, where does a neighbour pair change more than one bit?
2. If you already have a valid list for n - 1 bits, what does adding one more bit do to it?
3. Where do the two halves meet, and which values sit next to each other there?
4. Why does reversing the second half fix the meeting point?
5. What is the first and last value of the finished list, and why do they differ in one bit?

## Traps

- **Counting up in plain binary.** Ask: "What happens between 1 and 2?" Let them run `five-bits`.
- **Shifting the wrong way.** Ask: "Does 0 change to 1 or to 3 when you apply the formula?" Let them run `six-bits`.

## Prerequisites

- Binary numbers, and the bitwise OR and XOR operations.
- Building a list in place by appending to it.
