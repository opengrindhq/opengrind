## Pattern

Build the answer one bit at a time, from the top, and test each bit with a set of prefixes. This is a greedy choice, checked by a lookup.

## Key insight

The first digits of an XOR come only from the first digits of the two numbers. So a set of shortened numbers can say whether some pair gives the answer so far with one more 1. A 1 in a high place is worth more than all the lower places together, so a 1 that can be had is always kept.

## Questions that lead there

1. Show `question`. Where does the XOR of 9 and 12 have a 1, and why?
2. How would you find the largest XOR with no cleverness at all? Show `every-pair`, then step through it.
3. Roughly how many pairs is that for 200,000 numbers?
4. Think of the answer as five binary digits. Which digit would you most like to be a 1? What are all the lower ones worth together?
5. Show `prefix`. If you see only the first two digits of 30 and 4, what do you know about their XOR?
6. You have a prefix, and you know the XOR you want. Which partner do you need?
7. How do you find out quickly whether that partner is in the list?
8. Show `top-down`, then step through it. At the 4s place, why must the digit be a 0?
9. At the 8s place two pairs work. Do you have to choose one?
10. What is the highest place a number up to 2^31 - 1 can use?

## Traps

- **Comparing neighbours after sorting.** Ask whether the best partner is always the nearest value. Let them run `sorted-neighbours-trap`.
- **Starting one place too low.** Ask how many binary digits 2^31 - 1 has. Let them run `top-bit-pair`.
- **Keeping the 1 when no pair gives it.** Ask what the 4s place would hold then, and whether any pair has that XOR. Let them run `sorted-neighbours-trap`.
- **Choosing a pair at the first digit.** Ask what happens if that pair does badly at the next place. Let them run `sorted-neighbours-trap`.

## Prerequisites

- Binary digits, and dropping the last ones with a right shift.
- What XOR gives, and that it undoes itself: if `a ^ b = c`, then `a ^ c = b`.
- Sets and fast lookup.
