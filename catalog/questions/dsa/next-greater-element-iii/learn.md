## Pattern

Stepping to the next number the same digits can make, by changing the number as far to the right as you can and by as little as you can.

## Key insight

Read from the right, the number ends in a tail of digits that never rises. That tail is in its largest order, so nothing inside it can make the number larger. The digit just before it is the one to raise. Because the tail is already in order, one walk finds the digit to raise it to, and reversing puts the rest in its smallest order.

## Questions that lead there

1. Show `question`. Two numbers use the same digits. When you compare them from the left, which place decides?
2. With no cleverness at all, how would you find the answer? Show `every-number`, then step through it.
3. How many arrangements do ten digits have?
4. To go up by as little as possible, should you change a digit near the left or near the right?
5. Show `raise-one` at its start. Can the last digit be raised? Can the one before it? Step until `i` stops.
6. What is true of every digit in the grey tail? Why can't a change inside it make the number larger?
7. Which digit in the tail should replace the one at `i`? From which end do you find it first? Step until the swap.
8. The number is now larger. What order should the tail be in? After the swap, does it still fall? Step to the end.
9. What if `i` finds nothing to raise? Show `none-to-raise`, then step through it.
10. Can a larger rearrangement exist and still not be the answer? Show `too-big`, then step through it.
11. Say the smallest larger digit appears twice in the tail. Which copy do you swap, and what happens to the tail if you take the other one?

## Traps

- **Swapping with the first larger digit from the left of the tail.** The tail falls, so that is its largest digit. Ask which larger digit makes the smallest raise. Let them run `swap-not-adjacent`.
- **Looking only at the last two digits.** Ask whether the digit to raise is always next to the end. Let them run `last-pair-trap`.
- **Leaving the tail in its old order.** Ask whether a smaller tail would still give a larger number. Let them run `example-4`.
- **Swapping with the leftmost of two equal digits.** Ask whether the tail still falls after the swap. Let them run `equal-swap-targets`.
- **Treating equal digits as rising.** Ask what swapping two equal digits changes. Let them run `repeated-digit`.
- **Forgetting the 32-bit limit.** Ask what the next number after 1999999999 is, and whether it fits. Let them run `all-nines-overflow`.

## Prerequisites

- Place value: a digit further left counts for more.
- Reading a number as a list of digits, and back.
- Swapping two values, and reversing part of a list.
