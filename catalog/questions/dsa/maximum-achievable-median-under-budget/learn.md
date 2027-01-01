## Pattern

Binary search on the answer, where a greedy check prices each guess at its cheapest.

## Key insight

A median of v needs (N + 1) / 2 students on v or more. The cheapest are those who can reach v and have the largest lows. If v is over budget, so is every higher median.

## Questions that lead there

1. Show `question`. What is the least the five students can cost together?
2. How many of the five marks must be 7 or more for the median to be 7 or more?
3. Let's price a median of 7. Show `one-median`. Who can never help, and why?
4. Of the students left, which three cost least to lift to 7? Show the lift.
5. What should the other two students get? Now show the total. Does it fit?
6. So one total settles one median. How would you find the largest that fits, with no cleverness? Show `try-each`, then step through it.
7. Why did the first try fail? Would a bigger budget have helped?
8. How many tries could that take when marks go up to 100,000?
9. A median of 7 was over budget. What does that say about 8 and 9, without pricing them?
10. And if a median fits, what does that say about the lower ones?
11. So which median would you price first? Show `halve-medians`, then step through it.
12. When two medians are left, which one should mid be, and why?

## Traps

- **Ignoring the upper ends.** Lifting students who can't reach the median. Let them run `eligibility-trap`, where it returns 5 instead of 4.
- **Lifting the first students who can reach it.** The cheapest have the largest lows, wherever they stand. Let them run `rising`, where it returns 7 instead of 9.
- **Not counting who can reach it.** Two students can't hold up the median of five. Let them run `uneven-cost`.
- **Counting a saving.** A student who starts above the median costs nothing. They don't give marks back. Let them run `example-3`, where it returns 8 instead of 7.
- **Lifting one student too few.** The count is (N + 1) / 2, not N / 2. Let them run `example-1`.
- **Rounding mid down.** The loop never ends once lo fits and hi is next to it. Let them run `example-1`.

## Prerequisites

- Binary search over a range of numbers.
- What a median is, and sorting a list.
- Saying why a greedy choice is the cheapest one.
