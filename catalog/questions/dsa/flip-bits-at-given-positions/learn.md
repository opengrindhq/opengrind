## Pattern

Changing chosen bits of a number: make a second number whose single 1 marks the bit, then combine the two in one operation.

## Key insight

XOR with 1 turns a bit into its opposite, and XOR with 0 leaves it alone. So XOR with a number that has one 1, at position p, flips the bit at position p and nothing else.

## Questions that lead there

1. Show `question`. Flip the first listed position. What number do you have now?
2. Position 2 is in the list twice. What has happened to that bit by the end?
3. How much does a number change when one of its bits goes from 0 to 1? And from 1 to 0?
4. How would you find out which way a flip goes? Show `worth-change`, then step through it.
5. What does that version work out again for every position, and what does it have to ask each time?
6. Take one bit and a 1. Which operation gives the opposite of the bit, whichever it is?
7. What does the same operation give when you use a 0 instead of the 1?
8. So which number would you combine with 5 to flip position 2 and nothing else? Show `mask-flip`, then step through it.
9. How do you make that number for any position p?
10. In the last step, which bits differ from num, and why is position 2 not one of them?

## Traps

- **Removing repeated positions.** Ask what two flips of the same bit do. Let them run `duplicates-trap`.
- **Using OR.** Ask what OR does to a bit that is already 1. Let them run `example-2`.
- **Shifting by p instead of p - 1.** Ask how far a 1 must move to reach position 1. Let them run `example-1`.
- **Reading the bit from num every time.** Ask which number the second flip of a bit should look at. Let them run `example-3` with the add-or-subtract version.

## Prerequisites

- Binary numbers, and what each bit is worth.
- Going through a list once with a loop.
