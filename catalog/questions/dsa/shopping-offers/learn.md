## Pattern

A choice made again and again over a shrinking basket, where the same smaller basket comes up in many ways. Search every choice, and remember each basket's answer (memoization).

## Key insight

The least cost to finish a basket depends only on what is still needed, not on what was bought before. So each leftover basket is worked out once, and read from then on.

## Questions that lead there

1. Show `question`. What does everything cost if you buy it one piece at a time?
2. Can you use both bundles here? What stops you?
3. If no bundle is safe to pick first, what do you have to try?
4. After you take one bundle, what question is left?
5. Show `tries` and step through it. At each step, what does the bundle cost, and what does the blue basket cost? When is buying one piece at a time still the best?
6. Which two boxes ask the same question? Did the route to them change the answer?
7. How many different baskets can there be if 2 and 5 pieces are needed?
8. What would you store, and under what key, so that no basket is worked out twice?
9. Show `boxes` and step through it. What happens when a basket comes back, and why is that safe?

## Traps

- **Taking the biggest saving.** Ask whether that bundle uses up pieces that other bundles cover for less. Let them run `trap-best-saving`.
- **Taking a bundle with extra pieces.** Every count in the bundle must still be needed. Let them run `trap-overbuy`.
- **Using each bundle once.** A bundle can be bought again and again. Let them run `trap-once-only`.
- **Forgetting the pieces no bundle covers.** They are bought one at a time. Let them run `no-offer-fits`.
- **A key that only counts the pieces left.** Two baskets with the same number of pieces can cost different amounts. Let them run `example-1`.

## Prerequisites

- Recursion over a choice, and what ends it.
- Memoization: keeping a function's answers by its arguments.
- Tuples or strings as dictionary keys, since a Python list can't be one.
