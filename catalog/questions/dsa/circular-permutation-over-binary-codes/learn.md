## Pattern

Solve the task from an easy starting point, then move the whole answer with one XOR. The loop from 0 is the reflected Gray code, `i ^ (i >> 1)`.

## Key insight

XOR with a fixed number flips the same bits in every number, so two numbers that differed in one bit still do. A loop that begins at 0 then becomes a loop that begins at `start`. The loop from 0 comes from marking where each digit of `i` differs from the digit to its left.

## Questions that lead there

1. Show `question`. Which digit changes on each row, and what does the last row have to match?
2. What happens if you count up from 0? Which step breaks first, and how many bits does it change?
3. Suppose I hand you a list that follows the rules but begins at 0. You need it to begin at 6. What could you do to 0 to get 6?
4. Do the same to every number. Two neighbours were one bit apart. How far apart are they now?
5. Show `move-start`, then step through it. Why is the purple digit in the same column on both sides?
6. What about the step from the last number to the first?
7. Now we need the loop from 0. When you count from 3 to 4, which digits flip? Which pairs of neighbouring digits compare differently afterwards?
8. Show `build-loop`, then step through it. Why does only one digit of the code change, however many digits counting flips?
9. The last `i` is all ones. What is its code, and how far is that from 0?
10. Put both parts together. What is the number at position `i`?

## Traps

- **Forgetting start.** The loop from 0 is only half the task. Ask: "Which number must come first?" Let them run `two-bits-two`.
- **Counting up and using XOR with start.** XOR keeps every difference, the bad ones too. Ask how many bits change from 1 to 2. Let them run `two-bits-zero`.
- **Adding start instead of XOR.** Adding carries into other bits. Ask: "With start 5, what do 0 and 1 become?" They become 5 and 6, two bits apart. Let them run `four-bits-five`.
- **Shifting the wrong way.** Ask: "What does position 1 give?" Shifting left gives 3, two bits from 0. Let them run `two-bits-zero`.

## Prerequisites

- Binary numbers, and what each place is worth.
- XOR: it gives 1 where two bits differ, and flips a bit when the other one is 1.
- Shifting a number right by one.
