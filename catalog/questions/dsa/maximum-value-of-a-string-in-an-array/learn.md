## Pattern

One pass over the array: turn each item into a number on its own, and keep the largest number seen.

## Key insight

A string's value depends only on that string, and one letter anywhere in it decides the rule. So one read of its characters gives the value: build the number digit by digit, and switch to the length at the first letter.

## Questions that lead there

1. Show `question`. What is `"cat7"` worth? What is `"090"` worth?
2. What do you have to know about a string before you can pick its rule?
3. Does the value of one string ever depend on another string?
4. What is the plainest way to get the answer once every string has a value? Show `sorted-list`, then step through it.
5. We sorted the whole list. How many of its values did we use?
6. So what is the least you need to remember while going through the strings?
7. You have read `9` and the next digit is `0`. How do you get 90 from those two?
8. What does a 0 at the front do to that sum? Show `one-pass`, then step through it.
9. What should happen when a letter turns up after five digits? Let them answer, then show `late-letter` and step through it.
10. Why is it safe to start the best at 0?

## Traps

- **Keeping the digits read before a letter.** `"98765a"` is worth 6, not 98765. Let them run `digits-then-letter`.
- **Skipping the strings with letters.** They still count, by their length. Let them run `letters-win`.
- **Taking the larger of the length and the number.** A string of digits never uses its length, so `"000"` is worth 0, not 3. Let them run `zero-only`.
- **Comparing the strings themselves.** Dictionary order puts `"x"` after `"090"`, but `"x"` is worth only 1. Let them run `example-1`.

## Prerequisites

- Looping over an array and over the characters of a string.
- Keeping the largest value seen so far.
