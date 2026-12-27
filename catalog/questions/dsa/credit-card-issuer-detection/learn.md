## Pattern

Prefix matching: read just enough of the start of a string to test it against each range.

## Key insight

Each range needs a fixed number of first digits. Read that many, compare them with the two ends of the range, and skip the range when the number is too short.

## Questions that lead there

1. Show `question`. Which of the sixteen digits did you look at to find the issuer?
2. You could list every opening that names an issuer. How many entries would Fenwick add?
3. What two numbers describe the whole Fenwick range? How would you test a card against them?
4. How many digits must you read for Lynx? For Heron? For Fenwick?
5. Which range would you test first, and what does one digit rule out? Show `walk`, then step through it.
6. At the second step, why do two rows go at once?
7. Quill matches at the third step. Why is it safe to stop without testing Fenwick?
8. Now the number is 600. Could you test Fenwick with "starts with 60"? Show `too-short`, then step through it.
9. What should happen if no range matches?
10. What changes if the Quill test uses "less than 305"? Show `end-left-out` and find the step that goes wrong.

## Traps

- **Leaving out the top end of a range.** Testing "less than 305" loses 305 itself. Let them run `quill-high-trap`, which then gives Unknown and not Quill.
- **Testing Fenwick as "starts with 60".** It works until the number is short. Let them run `fenwick-short`: 600 comes out as Fenwick, but it has only three digits.
- **Padding a short number with zeros.** 30 becomes 300, which looks like Quill. Let them run `two-digits-30`, where the answer is Unknown.
- **Reading digits that aren't there.** In Java, taking the first two characters of a one-digit string throws an error. Let them run `one-digit-six` in Java without the length check.

## Prerequisites

- Taking the first few characters of a string.
- Turning a string of digits into an integer.
- Comparing a number with both ends of a range.
