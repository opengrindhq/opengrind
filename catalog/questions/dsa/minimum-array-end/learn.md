## Pattern

Bit manipulation: keep the ones a condition needs, and count in the places it leaves free.

## Key insight

Every element must have all the ones of `x`. In the numbers that do, the digits in the free places, where `x` has a 0, count 0, 1, 2 and so on. The last of `n` elements has count `n - 1`, so its free places hold `n - 1` in binary.

## Questions that lead there

1. Show `question`. For the AND to have a one in some place, what must every element have there?
2. What is the smallest number that has all the ones of x? Can it start the array?
3. How would you find the next element with no cleverness? Show `walk`, then step through it.
4. Why did the walk cross out every number from 8 to 13?
5. How many numbers would it check for n = 100,000,000 and x = 1?
6. Which places of an element can change, and which can't? Show `elements` at its start.
7. What do the blue digits read in the next element, and the one after? Step through the rest.
8. The first element has count 0. What count does the last of n elements have?
9. How do you write that count into x? Show `jump`, then step through it.
10. When can the loop stop?
11. What if you use only the places to the left of x? Show `wrong-places`.

## Traps

- **Adding n - 1 to x.** Ask whether 5 + 1 still has every one of 5. Let them run `pair-five`.
- **Using only the places above x.** Ask which free place is worth the least. Let them run `gap-trap`.
- **A 32-bit answer or shift.** Ask how many binary digits the answer can have. Let them run `wide-result`.

## Prerequisites

- Writing a number in binary, and what each place is worth.
- Bitwise AND and OR, and shifting by one place.
- Integer sizes: when a value needs more than 32 bits.
