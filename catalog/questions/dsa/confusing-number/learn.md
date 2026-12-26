## Pattern

Take digits off the end of a number with remainder and division, and write what each one reads as into a new number.

## Key insight

After the turn, the last digit of `n` comes first. It is also the first digit that remainder and division give us. So writing each new digit on the right puts them all in order, and one comparison with `n` at the end settles the answer.

## Questions that lead there

1. Show `question`. Turn the page in your head. What does 89 read as now?
2. Which digit of 89 comes first after the turn? What did it read as before?
3. How would you do it with text, and what would you do with zeros at the front?
4. Now without text. How do you get the last digit of a number, and how do you remove it?
5. You have written a 6, and the next digit is 8. What must you do to the 6 before you add the 8? Show `build`, then step through it.
6. Why do the digits arrive in the right order?
7. What will 60 read as? Show `zero-in-front`, then step through it. Which line of code drops the zero?
8. You meet a 4. Do you need to look at any other digit? Show `cant-turn`.
9. Both digits of 69 change. Does the number?
10. What if each digit stayed in its own place? Show `in-place`, a version that does that on 69, then step through it.
11. What does the code do for 0?

## Traps

- **Turning each digit in its place.** Ask: "When the page turns, which digit of 69 comes first?" Let them run `trap-in-place`.
- **Returning false for a zero at the front.** Ask: "What does the statement say happens to that zero?" Let them run `trap-leading-zero`.
- **Only checking that every digit can be turned.** Ask: "What does 11 read as after the turn?" Let them run `example-3`, then `palindrome-turn`.
- **Skipping digits that can't be turned.** Ask: "What does a 2 read as upside down?" Let them run `two`, then `invalid-middle`.

## Prerequisites

- Remainder and whole-number division by 10.
- Place value: tens and ones.
- Looking up a value in a small table, such as a dictionary or an array.
