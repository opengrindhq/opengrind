## Pattern

Binary search on the answer. There is no list to search, only the range of numbers that could be the root, and a test that says too small, too big or a match.

## Key insight

A larger number always has a larger square. So one try in the middle settles a whole side: too small rules out everything below it, and too big rules out everything above it.

## Questions that lead there

1. Show `question`. Is 49 a perfect square? How would you check 50?
2. If I hand you a number, how can you test whether it is the root without a square root function?
3. What would you do with no cleverness at all? Show `every-number`, then step through it. Which of those tries could you have skipped, and why?
4. When may the count stop? Show `count-up`, then step through it.
5. In its last step, one try ruled out many numbers. How many did each earlier try rule out?
6. If one number is too small, what do you know about every smaller one? So which number should we try first?
7. Show `halve`, then step through it. After each step, ask which numbers are left.
8. How do we know that the answer for 10 is false? What do low and high look like then?
9. Show `found`, then step through it. How many tries would counting up take for 49?
10. How many tries for the largest num, about two billion?

## Traps

- **Halving the number for the top.** Ask: "What is half of 1, rounded down? Which numbers does the loop try then?" Let them run `one`.
- **Stopping with one number left.** Ask what the loop does when low and high are the same number. Let them run `one`.
- **Keeping the middle in the range.** Moving low to mid, not past it, can try the same number forever. Let them trace `example-4`.
- **Guessing the largest root.** A cap that is one too small misses the largest square. Let them run `largest-square`.
- **Overflow when squaring.** Ask how large the first middle is for a num of about two billion, and how large its square is. Let them run `largest-square` with 32-bit integers.

## Prerequisites

- Binary search in a sorted list.
- Integer division, for a middle that is rounded down.
- The largest value a 32-bit integer can hold.
