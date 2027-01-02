## Pattern

Backtracking: grow a string one character at a time, and refuse a character the moment it breaks the rule.

## Key insight

The rule is about neighbours, so a new character can only clash with the one just before it. A 1 is always safe. A 0 is safe at the start or after a 1.

## Questions that lead there

1. Show `question`. Why is 100 left out, and why is 101 returned?
2. How would you find every good string with no cleverness at all? Show `every-string`, then step through it.
3. Look at 000 and 001. After how many characters was each one lost? What did writing the third one gain?
4. Now build a string from the left. It ends in a 1. Which characters may come next?
5. It ends in a 0. Which characters may come next? Do you need to look further back than that?
6. The string is empty. Is a 0 allowed? Show `grow`, and step to the single 0.
7. What did crossing out one box save there? Step on to the end.
8. Can a string you have started ever get stuck, with no character allowed?
9. How many good strings are there for lengths 1, 2 and 3? What about length 4, and why?

## Traps

- **No zero at the start.** "A 0 needs a 1 before it" loses every string that starts with a 0. Let them run `example-1`: 01 is missing.
- **Treating length one as special.** A lone 0 has no neighbour, so it is good. Let them run `single-character`.
- **Checking only the two ends of a finished string.** Two zeros in the middle get through. Let them run `length-four`: 1001 is returned.
- **Looking one character too far back.** Testing the character before the last one lets 00 through. Let them run `example-1`.
- **Not undoing with a shared buffer.** If the last character isn't taken off after a call returns, the next choice starts from the wrong string. Let them run `example-1`.

## Prerequisites

- Functions that call themselves, and what happens when a call returns.
- Adding a character to a string, and reading its last one.
