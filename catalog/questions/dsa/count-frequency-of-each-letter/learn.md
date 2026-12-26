## Pattern

Frequency counting: count how often each value of a small, fixed set appears, in one pass.

## Key insight

The letters have a fixed order, so the code of a letter minus the code of `a` is a ready-made slot from 0 to 25. Each letter read adds one to its own slot and to no other. One pass gives every count, and the slots nobody touches stay at 0.

## Questions that lead there

1. Show `question`. How would you count just one letter, such as `s`?
2. How would you get the counts of all the letters that way? How many passes over the string is that?
3. Show `each-letter`, then step through it. What does the pass for a do with the b and the n's it reads? What do the grey passes find?
4. Could one pass move several counts along at once? What would each letter need to know?
5. The letters run in a fixed order, and so do their codes. How do you get a number from 0 to 25 out of a letter, with no searching?
6. Show `one-pass`, then step through it. Why does a repeated letter always land on the same count?
7. What does a slot hold for a letter that never appears? Is that the count we want?
8. Would it be enough to mark which letters appear? Show `marked-once`, then step through it. What did the set lose?
9. For 10,000 letters, how many letters does each way read?

## Traps

- **Marking each letter once.** Ask what the answer should show when a letter repeats. Let them run `banana`.
- **Missing the last letter of the alphabet.** Ask which slots the code can reach, and which letter has the last one. Let them run `zebra`.
- **Counts too small for a long string.** Ask what the largest count can be, and how many values one byte can hold. Let them run `all-z`.
- **Returning only the letters found.** Ask how many numbers the answer always has. Let them run `two-same`.

## Prerequisites

- Reading a string one letter at a time.
- Letter codes, and turning a letter into a number by subtracting the code of another letter.
- Lists of a fixed size, read and changed by position.
