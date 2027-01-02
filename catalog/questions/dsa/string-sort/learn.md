## Pattern

Counting sort. When only a few different values can appear and their order is known, count them instead of comparing them.

## Key insight

The alphabet fixes the order of the 26 letters before we read the string. Only the number of copies is missing. So count each letter in its own slot, then write the slots out from a to z.

## Questions that lead there

1. Show `question`. How would you put these letters in order by hand, and how many would you look at each time?
2. What would that cost for 100,000 letters?
3. A built-in sort compares letters. What does each comparison tell you, and did you already know it?
4. How many different letters can appear? What do you know about their order before reading the string?
5. So what is the one thing the string still has to tell you?
6. Where would you keep that, and how do you get from a letter to its slot? Show `count`, then step through it.
7. Both copies of l went to one slot. Why is a number enough to remember them?
8. The counts are final. How do you get the answer from them? Show `write`, then step through it.
9. What does a slot with a count of 0 do?
10. What happens if the second walk stops one slot early? Show `drop-z`, then step through it.
11. What are the time and the extra space?

## Traps

- **Stopping the walk at y.** Ask which slot the second walk reads last, and which letter that is. Let them run `z-trap`.
- **Writing each letter once.** Ask how many copies of a should come out. Let them run `banana`.
- **Using the letter's code as the slot.** Ask what the code of a is, and how many slots there are. Let them run `example-3`.

## Prerequisites

- Strings, and the character code of a letter.
- Arrays and index arithmetic.
- Building a new string one letter at a time.
