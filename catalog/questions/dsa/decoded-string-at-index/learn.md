## Pattern

Work backwards through a short description of something huge. Keep only its length and the one place you care about.

## Key insight

Every copy a digit makes reads the same. So the remainder by one copy's length gives a place in the first copy with the same letter. From the end of the string, each digit can be undone that way, and each letter is either the answer or taken off.

## Questions that lead there

1. Show `question`. Which characters of the string made this tape so long?
2. How would you find the letter with no cleverness at all? Show `build`, then step through it.
3. Look at its last row. Could you work out those lengths without the tape?
4. How long could the tape get for a string of 100 characters?
5. The last digit made copies that read the same. If your place is in the second copy, where else is that letter?
6. How do you get the length of one copy, and then your place in the first one?
7. If the last character is a letter instead, where on the tape is it? What if that isn't your place?
8. Show `walk-back`, then step through it. Before each step, ask for the new length and the new `t`.
9. Would subtracting one copy's length do the same job as the remainder? Show `one-subtraction`, then step through it.

## Traps

- **Subtracting one copy's length, once.** Ask: "With a digit 3, how many whole copies can come before your place?" Let them run `trap-three`, then `trap-nine`.
- **Mixing up counting from zero and from one.** A place counted from zero is compared with the length minus one. Ask which place the last letter has on a tape of two letters. Let them run `k-at-end`.
- **Writing the tape out.** Ask how long it gets when the digit 9 comes many times in a row. Let them run `tall-tape`.
- **A length that is too small a type.** In C++ and Java, ask what the largest 32-bit integer is. Let them run `tall-tape`.

## Prerequisites

- Strings, and reading them from either end.
- Integer division and remainders.
