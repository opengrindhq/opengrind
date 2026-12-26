## Pattern

Counting pairs of a value and its negative by multiplying their copies.

## Key insight

Every copy of a value pairs with every copy of its negative, and with nothing else. So a positive value adds its copies times the copies of its negative. Each pair has exactly one positive value, so skipping the negative values counts each pair once.

## Questions that lead there

1. Show `question`. How would you count the pairs with no cleverness at all?
2. Show `every-pair`, then step through it. How many cells does one comparison settle?
3. How many pairs of positions is that for 100,000 values?
4. The list in `every-pair` has two 7s. Do they pair with different numbers, or the same ones?
5. If a value has 3 copies and its negative has 2, how many pairs do they make?
6. What do you need to know about each value before you can work that out? How many passes over the list does it take?
7. Show `settle-values`, then step through it. Why does 4 settle two whole rows on its turn?
8. Why is it safe to skip -4 and -2?
9. Show `both-sides`, then step through it. What does a red cell mean, and what does it do to the total?
10. What does a positive value add when its negative isn't in the list?

## Traps

- **Ignoring copies.** Ask: "If a value has two copies, how many pairs does one copy of its negative make?" Let them run `duplicate-trap`.
- **Giving negative values a turn too.** Ask: "Is the pair at positions 0 and 1 different from the pair at positions 1 and 0?" Let them run `double-count-trap`.
- **A 32-bit total.** Ask: "How many pairs do 50,000 copies of 7 and 50,000 copies of -7 make?" In C++ or Java, let them run `overflow-row`.

## Prerequisites

- Lists and a single pass over them.
- Reading and updating a dictionary or map by key, and what a look-up costs.
