## Pattern

Backtracking: take one factor, split what is left in the same way, then take the factor back and try the next. Fix the order of the factors, so each combination is built once.

## Key insight

Build every combination smallest factor first. What is left must be no smaller than the factor just taken, so no factor past the square root of what is left is worth trying. Each combination then has exactly one path.

## Questions that lead there

1. Show `question`. After you divide 18 by 2, what is left? Is that already a combination?
2. Can what is left be split again? Is that the same kind of problem?
3. How would you find every combination with no cleverness at all? Show `every-order`, then step through it.
4. Look at the orange boxes. What do they find, and why had it been found before?
5. If factors could only go from small to large, how many ways would there be to build 2, 3, 3?
6. So after taking a 3, which factors may come next?
7. Divide 18 by 6. How does what is left compare with the 6? Do we need that order?
8. From which factor on does that always happen?
9. Show `in-order`, then step through it. Why is each crossed box never needed?
10. The list of factors taken is shared by every call. What must a call do before it tries its next factor?

## Traps

- **Stopping at pairs.** Ask whether 30 can be split into three factors. Let them run `three-primes`.
- **Listing the number itself.** Ask whether one factor is a product of two or more. Let them run `prime-97`.
- **Repeats in a different order.** Ask whether 2 then 32 differs from 32 then 2 here. Let them run `power-of-two-64`.
- **Stopping just before the square root.** Ask what happens when both factors are equal. Let them run `square-of-prime`.
- **Each factor used once.** Ask whether the next factor may equal the last one. Let them run `power-of-three-81`.
- **Forgetting to take the factor back.** Ask what the shared list holds when the loop moves on. Let them run `composite-36`.

## Prerequisites

- Division with no remainder, and square roots.
- Recursion, and how each call keeps its own value of what is left.
- A list that grows as a search goes deeper and shrinks as it comes back.
