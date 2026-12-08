## Walk up one number at a time

Start at 1 and test each number. Count the ones that a or b divides, and stop at the nth. This is correct, but the walk is as long as the answer, which can reach tens of trillions. O(answer) time, O(1) space.

## Merge the two lists of multiples

The magical numbers are the multiples of a together with the multiples of b. Keep the next multiple of each, take the smaller, and advance it. When both are equal, take the number once and advance both. Repeat n times. The steps come out in order, so the nth step is the answer. O(n) time, O(1) space. With n near a billion, this is too slow.

## Count with inclusion-exclusion, then binary search

For any limit x, the magical numbers up to x number x // a + x // b - x // lcm(a, b). The lcm term removes the common multiples that were counted twice. The count never drops as x grows, so binary search for the smallest x whose count reaches n. Search the true values, and take the modulus only at the end. The search runs over at most n times the smaller divisor, so it takes about 46 steps at the largest inputs. O(log(n * min(a, b))) time, O(1) space.

## Walkthrough

Take n = 3 with a = 4 and b = 6. The merge gives 4, then 6, then 8. The count formula agrees: at x = 6 it gives 1 + 1 - 0 = 2, which is short of 3. At x = 8 it gives 2 + 1 - 0 = 3, so the answer is 8.
