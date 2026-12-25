## Pattern

Build the few answers that can win, then compare them. Here a palindrome can be built directly, so there is no need to search for one.

## Key insight

A palindrome is fixed by its left half, and a larger left half makes a larger palindrome. So only three halves matter: the number's own, one lower and one higher. Two more candidates cover a change of length: all nines with one digit fewer, and a 1, zeros, then a 1 with one digit more.

## Questions that lead there

1. Show `question`. Why isn't the answer 99? Which of the other two is nearer?
2. How would you find the nearest palindrome with no cleverness at all? Show `walk`, then step through it.
3. Why is the first palindrome met the nearest? How long could this take for an 18-digit number?
4. If I give you the left half of a four-digit palindrome, how much is left to choose?
5. What happens to the palindrome when its left half goes up by one?
6. Show `candidates` at its start. The number is 1997. Which left half makes a palindrome that must be below it? Which one must be above it?
7. So which halves can we cross out without measuring? Step through the first three steps.
8. Now measure the candidates. Step through the rest. Which one wins, and by how much?
9. What does the left half of 1000 become when you lower it by one? Show `power-of-ten`, then step through it.
10. Which candidate saves us there? Which one saves us at 99?

## Traps

- **Stopping at the number's own left half.** Ask: "What if that palindrome is the input itself, or the next one up is nearer?" Let them run `carry-case`.
- **Forgetting that the length can change.** Ask: "Could a palindrome with one digit fewer be the nearest?" Let them run `ten-tie`. Then ask about one digit more, and let them run `all-nines-odd`.
- **Going up on a tie.** Ask: "When two palindromes are equally near, which one is the answer?" Let them run `ten-tie`.
- **Returning the input.** Ask: "Is the input allowed as its own answer?" Let them run `palindrome-input`.
- **Copying the middle digit.** Ask: "With five digits, which digit has no partner?" Let them run `mirror-wins`.
- **Forgetting that zero is a palindrome.** Ask: "Which palindromes are next to 1?" Let them run `one`.

## Prerequisites

- Strings, and reversing one.
- Absolute difference, and comparing with a rule for ties.
- 64-bit integers, or `BigInt` in JavaScript.
