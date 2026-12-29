## Pattern

Make only the numbers that count, each from a shorter one, and let a queue hand them back smallest first.

## Key insight

Every longer valid number is a shorter valid one with a 2 or a 5 on the end. A smaller number always has smaller children. So children that join a queue as their parents are kept come out already in order.

## Questions that lead there

1. Show `question`. Why is 25 in the list when 56 is not?
2. How would you find them all with no cleverness? Show `every-number`, then step through it.
3. How many of those tests found a number? What happens when the limit is 10^16?
4. Take 525 and remove its last digit. Is what is left still made of 2s and 5s? Is that always so?
5. Now go the other way. What can we put on the end of 2? Show `children` up to the children of 2, then the rest.
6. Compare the children of 22 with the children of 25. Which are smaller, and why? Show the last stage of `children`.
7. When 2 is kept, 22 and 25 are found. Where should they wait so that 5 still comes first? Show `grow`, then step through the kept numbers.
8. The next number is 52, and the limit is 52. Do we keep it? Do we need its children? Step `grow` once more.
9. After that, can any number still in the queue be kept? Step to the end.

## Traps

- **Keeping the limit itself.** Ask whether 5 is less than 5. Let them run `exact-limit-trap`.
- **Following children at once.** Ask which number should come right after 2. Let them run `example-1`.
- **Adding the 5 before the 2.** Ask which child is smaller, 22 or 25. Let them run `example-1`.
- **Starting the answer with 2 and 5.** Ask what the answer is when the limit is 1. Let them run `example-2`.

## Prerequisites

- Putting a digit on the end of a number: times 10, plus the digit.
- A queue, a line where items join at the back and leave at the front.
