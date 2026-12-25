## Pattern

Choose the k largest items with their positions, then use the positions to put them back in list order.

## Key insight

The order of the numbers never changes their total. So first choose the k largest numbers, and let their positions fix the order afterwards.

## Questions that lead there

1. Show `question`. Which two numbers would you choose here, and in which order do you return them?
2. How would you find the answer with no cleverness at all? Show `every-choice`, then step through it.
3. Five numbers gave ten pairs. What happens with 1000 numbers and k = 500?
4. If you add the chosen numbers in another order, does the total change?
5. So if order did not matter, which k numbers would you take? Could a number you left out ever do better?
6. Show `rank-once` at its first stage, then add the ranking. What must each number carry with it, and why?
7. Add the numbers kept. Can we return them in ranking order? Ask before you add the move back.
8. How do you get them in list order? Now add the answer.
9. If a number appears three times, how many copies can you keep? Show `one-copy`, then step through it.

## Traps

- **Returning the numbers from smallest to largest.** Ask: "Does 2 come before 3 in this list?" Let them run `keep-original-order`.
- **Returning the numbers in ranking order.** Ask: "Which of the two kept numbers comes first in the list?" Let them run `negatives-only`.
- **Keeping one copy of each number.** Ask: "If 2 appears three times, how many of them can you choose?" Let them run `repeats-count`.
- **Leaving out negative numbers.** Ask: "You must choose exactly k. What if every number is negative?" Let them run `one-negative`.

## Prerequisites

- Sorting a list by a key of your own.
- Reading a list by position.
