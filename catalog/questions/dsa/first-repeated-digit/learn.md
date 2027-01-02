## Pattern

A seen set: read once from the left, remember what has passed, and check each new item against it.

## Key insight

At each digit, the only question is whether it appeared before. Keep that answer ready for each of the ten digits, and one look replaces a search back through the string.

## Questions that lead there

1. Show `question`. Which digits repeat here? Which one comes back first?
2. How would you check whether the digit at one position is a repeat?
3. Show `look-back`, then step through it. Why is the first match the right answer?
4. Which digits does position 3 read again that position 2 had just read?
5. What does looking back tell you in the end? Do you need to know where the copy was?
6. How many different digits are there? What could you keep for each one?
7. Show `slots`, then step through it. What does a blue slot mean?
8. At the last step, 2 and 4 both started before the 1. Why is the answer still 1?
9. Should you check the slot before or after you mark it?
10. How many digits can you read before one must repeat? Show `ten-slots`, then step through it.

## Traps

- **Choosing the digit that starts first.** Ask which second copy they meet first. Let them run `first-occurrence-trap`.
- **Marking before checking.** Ask what the very first digit would find. Let them run `single-digit`.
- **Treating 0 as nothing found.** Ask what the code returns when the repeated digit is 0. Let them run `two-zeros`.
- **Checking the whole string for a copy.** A digit that comes back later is not a repeat yet. Let them run `example-2`.

## Prerequisites

- Reading a string from the left, by position.
- A set, or an array of ten true-or-false values.
- Turning a digit character into the integer it stands for.
