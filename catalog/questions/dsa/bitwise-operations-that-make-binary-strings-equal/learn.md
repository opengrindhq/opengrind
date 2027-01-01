## Pattern

An invariant: find what no move can change, then show that everything else can be changed.

## Key insight

A move can't lose the last 1, and it can't make a 1 out of 0s. A 1 that stays put can flip any other position. So unless the strings are equal already, the answer is whether both contain a 1.

## Questions that lead there

1. Show `question`. What does the move with `i = 1` and `j = 0` turn `100` into?
2. How could you answer with no insight at all, for very short strings?
3. Show `search`, then step through it. Which string is never reached, and what makes it different from the rest?
4. How many strings would that search visit for a length of 100,000?
5. Show `one-move` with only the values before the move. What does each row become? Now show the values after it.
6. Which rows end with no 1? So can a string ever lose its last 1, or gain its first?
7. Look at the rows where `s[i]` is 1. What happens to `s[j]`? What happens to `s[i]`?
8. So if one position holds a 1, how would you fix all the others? Where must that 1 stand at the end?
9. Show `fix`, then step through it. What does the first move do that the later ones don't?
10. The question asks only whether it can be done. What is left to check?
11. What if both strings are all 0s? Show `four-kinds`.

## Traps

- **Forgetting equal strings.** Ask: "How many moves do two equal strings need?" Let them run `all-zero-trap`.
- **Checking only the first string for a 1.** Ask whether a move can ever remove the last 1. Let them run `ones-to-zeros`.
- **Checking only the target for a 1.** Ask what a move does to two 0s. Let them run `lone-one-target`.
- **Making the keeper the XOR side of the move.** In the version that makes the moves, XOR can then clear the keeper. Let them run `flip-pair`.

## Prerequisites

- OR and XOR of two bits.
- Searching a string for a character.
