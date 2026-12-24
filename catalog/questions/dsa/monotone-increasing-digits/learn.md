## Pattern

A greedy repair: find the first place that breaks the rule, make the smallest change that fixes it, and make everything after it as large as possible.

## Key insight

A smaller number keeps some front digits of `n` and then goes lower at one position. Keep as many front digits as you can. The first drop says which digit to lower. Lowering it may open a new drop with an equal digit before it, so step back. After the lowered digit, 9s are the largest digits and never drop.

## Questions that lead there

1. Show `question`. Where do the digits of 120 drop?
2. How would you find the answer with no cleverness at all? Show `count-down`, then step through it.
3. From 109 down to 100, which two digits drop each time? Did changing the last digit ever help?
4. Take 13324. A smaller number keeps some front digits and then goes lower at one position. If it goes lower at position 2, what is the largest it can be?
5. Show `repair` at its start. Each row lowers one position. Which rows are larger, the top ones or the bottom ones?
6. Step to the first drop. Why can no row that keeps 1, 3, 3 work?
7. Lower the second 3 to a 2. What happens with the 3 before it?
8. Why is it right to stop at row 1, and not go on to row 0?
9. What if the digit you lower is a 1 at the front? Show `front-zero`, then step through it.

## Traps

- **Not stepping back.** Ask: "After you lower a digit, is it still at least as large as the one before it?" Let them run `no-step-back-trap`.
- **Keeping the digit before the drop.** Ask whether the result can be bigger than n. Let them run `forgot-decrement-trap`.
- **Filling from the drop, not from the lowered digit.** After stepping back, the digits between the two can be 9s too. Let them run `example-4`.
- **Treating equal digits as a drop.** Ask what the answer is when all digits are the same. Let them run `repeated-digits`.

## Prerequisites

- Reading a number as its digits, and turning digits back into a number.
- Comparing neighbours in one pass over a list.
