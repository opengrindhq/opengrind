## Pattern

One pass over a string that keeps some characters and skips the others, in order. This is called filtering.

## Key insight

Whether a character stays depends only on that character. So test each one once, with one range from `0` to `9`, and add it to the end of a new string if it passes.

## Questions that lead there

1. Show `question`. Which characters belong in the answer?
2. Say you delete the first letter from the string. What happens to every character after it? Show `delete-in-place`, then step through it.
3. How many moves is that for 100,000 letters with no digit?
4. Does the choice for one character depend on any other character?
5. If you write the answer into a new string, where does each digit go?
6. How can one test cover all ten digits? Show `range-test`, then step through it.
7. Where does a space fall, and is `0` inside the range? Show `with-spaces`, then step through it.
8. What comes back when the string has no digits?
9. What changes if the test says less than `9`? Show `nine-lost`, then step through it.
10. What if you build an integer instead of a string? Show `zero-lost`, then step through it.

## Traps

- **Leaving out the last digit.** The test uses `<` where it needs `<=`. Ask: "Does `9` pass your test?" Let them run `nines-trap`.
- **Building an integer.** Zeros at the front are lost. Ask: "What is your number after it reads a zero first?" Let them run `ascending-spaced`.
- **Returning `0` when there are no digits.** The same integer idea gives `0`, not an empty string. Let them run `letters-only`.
- **Stepping forward after a deletion.** The next character slides into the gap and is never read. Ask: "After a deletion, what is at this position now?" Let them run `example-2`.

## Prerequisites

- Reading a string one character at a time.
- Comparing two characters with `<=`.
- Building a string piece by piece, or a list that is joined at the end.
