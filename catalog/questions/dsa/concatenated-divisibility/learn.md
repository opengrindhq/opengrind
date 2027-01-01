## Pattern

Dynamic programming over subsets. A state is the set of numbers placed so far and the remainder they leave. The set is stored as a bitmask.

## Key insight

Once you know which numbers are placed and the remainder they leave, the order they came in no longer matters. The numbers left can finish in exactly the same ways. So each pair needs working out only once.

## Questions that lead there

1. Show `question`. What makes an order good, and which good order do we return?
2. How would you find it with no cleverness at all? In what order would you try the orders?
3. You know the remainder of the digits so far. How do you get the new one after joining 8? After joining 12?
4. Show `every-order`, then step through it. Why can we stop at the first order that works?
5. How many orders do ten numbers have?
6. Go back to the step with the pink row. What do the two rows have in common after two numbers? Could they end differently?
7. So what is the least you must remember about the numbers placed so far?
8. How many such pairs are there for ten numbers and k = 100?
9. With every number placed, which remainders are a finish?
10. Show `can-finish`, then step through it. What does a box need to turn green?
11. Why are the boxes a row reads always filled already?
12. The table says an order exists. How do we get the smallest one? Show `smallest-first`, then step through it.
13. When we take a number, why will we never need to take it back?
14. How could one whole number stand for a set of placed numbers?

## Traps

- **Checking only the sorted order.** Ask: "If this one order fails, does that prove that none works?" Let them run `sorted-trap`.
- **Always multiplying by 10.** Ask how many places 10 or 12 pushes the earlier digits. Let them run `count-up-ten`.
- **Remembering only which numbers are placed.** Ask: "Does this set finish from every remainder?" Let them run `example-4`.
- **Trying the numbers in input order.** Ask which number should be tried first at each place. Let them run `sorted-trap`.
- **Comparing numbers as text.** Ask which comes first, 2 or 10. Let them run `example-3`.

## Prerequisites

- Remainders, and how they change when a digit is added at the end.
- Setting and testing single bits of a number.
- Dynamic programming: solving small cases once and building on them.
