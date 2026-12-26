## Pattern

A palindrome check with two pointers, after showing that the answer can only be 1 or 2.

## Key insight

A subsequence need not be side by side, so one turn can take every copy of a letter. With two kinds of letter, two turns always empty the string. One turn is enough only when it takes all of `s`, so `s` itself must be a palindrome.

## Questions that lead there

1. Show `question`. Which letters could one turn take from this string? Do they have to be side by side?
2. If you tested every set of letters for the first turn, how many sets would there be for 20 letters?
3. Take only the copies of one letter, wherever they stand. How do they read forwards, and backwards?
4. Show `what-a-turn-takes`, then step through it. Why does this work on every string of `a` and `b`? What does that say about the largest answer?
5. The string is never empty, so what is the smallest answer? What must a single turn take to reach it?
6. Show `matched`, then step through it. Why must the two letters under the pointers be equal? What about the middle letter?
7. Show `differs`, then step through it. What does the first match prove, and what does it leave open? Why can the check stop at the pair that differs?
8. Show `no-middle`, then step through it. It has both letters, so why is one turn enough?
9. What happens on a string of one letter?

## Traps

- **Counting the different letters.** Ask: "Can one turn take both kinds of letter together?" Let them run `palindrome-mixed-even`.
- **Always answering 2.** Ask: "Is there a string that one turn empties?" Let them run `palindrome-mixed-even`.
- **Checking only the ends.** Ask: "What do equal ends say about the letters between them?" Let them run `non-palindrome-ends-match`.

## Prerequisites

- Reading a letter of a string by its position.
- What a palindrome is.
- How a subsequence differs from a substring, whose letters are side by side.
