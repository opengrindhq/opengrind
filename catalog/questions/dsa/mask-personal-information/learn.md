## Pattern

String parsing: tell which format the text is in, cut out the parts that matter, and place them in a fixed form.

## Key insight

Very little of the text reaches the answer. An email gives its first letter, its last letter and its domain. A phone number gives a count of digits and its last four digits. Find those parts, and the rest of the mask is fixed text.

## Questions that lead there

1. Show `question`. Two kinds of text come in. What one character tells them apart?
2. Take the email address first. Which parts of it can you still read in the mask?
3. The rules lowercase both the name and the domain. When would you do that, before the cut or after it?
4. Show `email`, one stage at a time. What happens at each cut?
5. Two letters were hidden there. Why print five stars and not two? Show `always-five`.
6. Now the phone number. Do the plus sign and the spaces change anything in the mask?
7. So what would you do with them, and when? Show `phone` up to the digits.
8. The country code can have zero to three digits. From which end can you count safely?
9. How many digits are in front of the local number? What do they become? Show the rest of `phone`.
10. What if you counted before dropping the separators? Show `count-early`.
11. What should the mask start with when there are exactly ten digits?

## Traps

- **Leaving the domain as typed.** Ask: "Which parts of the address must be lowercase?" Let them run `mixed-case-domain`.
- **One star for each hidden letter.** It passes the first example, where five letters are hidden. Ask what a name of two letters would print. Let them run `shortest-email`.
- **Counting the separators.** Ask how many digits the number really has. Let them run `example-3`.
- **A plus sign with no country code.** Ask what goes in front when no digit is left there. Let them run `ten-digit-phone`.

## Prerequisites

- Searching a string for a character and splitting it there.
- Taking the first, the last and the last few characters of a string.
