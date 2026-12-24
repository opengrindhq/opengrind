## Pattern

Index marking: when the numbers are 1 to n and the list has n positions, the list itself can record which numbers were seen.

## Key insight

Each number x owns one spot, index x - 1. Make the value there negative when you read x. If it is already negative, x was read before. The absolute value still gives the number that was stored there.

## Questions that lead there

1. Show `question`. How would you find the repeats with no cleverness at all?
2. Show `every-pair`, then step through it. Why compare only with later numbers? How many pairs is that for 100,000 numbers?
3. For each number we read, what one thing do we need to know about the past?
4. What could remember that for us? Show `seen-set`, then step through it. How big can the set get?
5. The set stores a yes or no for each number from 1 to n. How many positions does our list have?
6. So which position could belong to the number 5? And to the number x?
7. That position already holds a number we may still need. How can we mark it and not lose that number?
8. Show `mark-the-spot` at its start, then step through it. At each step, ask whose spot the arrow reaches and whether it is marked.
9. At the third step, k reads a negative number. What does that minus sign tell us, and what does it not tell us?
10. Why can no other number have marked the spot for x?
11. Which number must the mark keep: the one just read, or the one in the spot? Show `wrong-mark`, then step through it.

## Traps

- **Writing the wrong number in the mark.** The spot must become minus its own number, not minus the number just read. Let them run `reversed-pair`.
- **Forgetting to subtract one.** The number n then points past the end of the list. Let them run `trap-at-n`.
- **Reading a marked number with its minus sign.** Ask what the number was before the mark. Let them run `two-late`.
- **Checking the sign of the number just read, or marking that one.** The mark belongs on the spot the number owns. Let them run `two-late`.
- **Stopping at the first repeat.** Ask how many numbers the answer can hold. Let them run `sorted-pairs`.

## Prerequisites

- Reading and writing a list by position.
- The absolute value of a number.
- What a set is, and what it costs in space.
