## Test each integer in turn

Count upward from 1. For each integer, divide out every factor of 2, 3 and 5. If what is left is 1, the integer is ugly, so count it. When the count reaches `n`, return that integer. Remember that 1 is ugly.

This is correct and short. But the nth ugly number grows quickly. For `n = 1,690` the answer is about 2.1 billion, so the loop runs that many times. Even `n = 1,000` needs about 51 million integers. That is far too many steps.

## Build the list with three pointers

Keep the list of ugly numbers found so far, starting with 1. Every ugly number after 1 is an earlier one times 2, 3 or 5. So the next one is the smallest of three products:

- the earliest listed number times 2,
- the earliest listed number times 3,
- the earliest listed number times 5.

Each factor has its own pointer. The pointer for a factor sits at the earliest listed number whose product with that factor has not been added yet. When a product is chosen, every pointer that produced it moves one step forward. Moving all tied pointers is what stops a number from being listed twice.

The list grows in order, because each new number is the smallest product still available. Each step does constant work, so the time is O(n) and the space is O(n).

On the first example, `n = 7`, the list grows as 1, 2, 3, 4, 5, 6 and then 8. After the sixth number, the pointers point at 4, 3 and 2. The three candidates are 2 × 4 = 8, 3 × 3 = 9 and 5 × 2 = 10. The smallest is 8, so the seventh number is 8.
