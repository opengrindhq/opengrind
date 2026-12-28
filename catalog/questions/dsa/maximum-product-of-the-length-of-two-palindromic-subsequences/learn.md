## Pattern

Bitmask dynamic programming: solve every set of positions once, then join each set with the positions it leaves over.

## Key insight

Once the first palindrome's positions are fixed, the second may use exactly what is left, and that is a set too. So one list, the longest palindrome inside each set, answers both halves.

## Questions that lead there

1. Show `question`. Which rule ties the two palindromes together?
2. Could you cut the string once and solve each side alone? Show `one-cut`, then step through it. What does every cut miss?
3. What are the choices for a single position? How many ways is that for the whole string?
4. In all those ways, what do you read again and again?
5. How many different sets of positions are there for 12 letters? Show `read-sets`, then step through it. Which sets get a zero?
6. A set is not a palindrome as a whole. Where would you look for the longest one inside it?
7. Show `pass-on`, then step through it. Why may a set take the number of a smaller set inside it?
8. Follow set 7 through the passes. Why does it need more than one?
9. The first palindrome gets one set. What may the second one use? Show `pair-sets`, then step through it.
10. Every pair of sets comes up twice, once each way round. Does that change the answer?

## Traps

- **Cutting the string once.** One palindrome may wrap around the other. Let them run `interleave-trap`.
- **Taking the longest palindrome first.** It can use up the letters the other one needs. Ask what is left after it, then let them run `example-1`.
- **Counting only sets that are palindromes as a whole.** Then no letter may go unused. Let them run `example-2`.
- **Pairing a set with itself, not with what is left.** Both palindromes would use the same letters. Let them run `four-same`.

## Prerequisites

- What a subsequence is, and how to check a palindrome.
- Bits of an integer: testing a bit, and switching one off.
