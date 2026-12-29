## Pattern

Build the largest answer one bit at a time, from the top. Test each bit by counting the values that can still give it.

## Key insight

A high bit is worth more than all the bits below it, so if `k` values can share it, the answer has it. Every value without it is then out, and lower bits are judged only on the values still in.

## Questions that lead there

1. Show `question`. When does a bit survive in the AND of the values you pick?
2. How would you find the answer with no cleverness at all? Show `every-pick`, then step through it.
3. Why does the count go back to 1 at some steps?
4. How many pairs do 100,000 values make? What if `k` is 50,000?
5. Which is worth more: the 8, or the 4, the 2 and the 1 together?
6. Four values have the 8, and we pick two. Can the best AND do without the 8?
7. So which values can never be in a best pick? Show `keep-from-the-top` up to the eight.
8. Now the 4. Which values should we count? Step through `keep-from-the-top` to the end.
9. Three values have the 2. Why is it still lost?
10. Three values are left. What is the AND of any two of them, and how many picks is that? Show `count-picks`, then step through it.
11. The products are huge, so we keep only remainders. Why can't we divide a remainder in the normal way?

## Traps

- **Judging each bit on all the values.** The bits kept may never meet in k values. Let them run `independent-bits-trap`: the code returns 5 with count 0, not 4 with count 1.
- **Starting from the low bits.** A small bit throws out the values that hold a big one. Let them run `independent-bits-trap`: the code returns 1, not 4.
- **Counting picks from the whole list.** Only the values that contain the answer count. Let them run `pair-trap-six`: the count is 6, not 1.
- **Counting only the values equal to the answer.** A value may have extra bits. Let them run `descending-eight`: the count is 0, not 56.
- **Testing for any shared bit.** A value must have every bit kept so far, not just one of them. Let them run `all-six`: the code returns 7, not 6.
- **Asking for more than k values.** Exactly k are enough. Let them run `single-element`: the code returns 0, not 9.
- **Starting one bit too low.** Values go up to 10^9, so bit 29 is needed. Let them start at bit 28 and run `big-values`: the code returns 463128576, not 999999488.
- **Dividing the remainders.** Use the modular inverse instead. Let them run `all-max`: the count is 0, not 149033233.

## Prerequisites

- Bitwise AND and OR, and reading a number in binary.
- Counting the ways to pick some items out of a group.
- Remainders, and raising a number to a power by repeated squaring.
