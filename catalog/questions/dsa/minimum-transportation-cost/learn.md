## Pattern

Sort two groups and match them in order, a greedy choice backed by an exchange argument.

## Key insight

A pair pays for its heavier item, and the lighter one is free. The heaviest item is paid for with any partner, so its free partner should be the heaviest item on the other side. Then the same holds for the items left.

## Questions that lead there

1. Show `question`. What does one pair cost, and which of its two items does that cost ignore?
2. When is there no way to pair everyone?
3. How would you find the smallest total with no cleverness at all? Show `every`, then step through it.
4. How many pairings are there for ten pairs?
5. Look at the last column of `every` again. Why was the 9 paid for every time?
6. Show `heaviest` at its first stage. If the 9 is paid for anyway, what can you still choose about its pair?
7. Which item would you most like to have for free? Show the second stage.
8. The 2 lost the 8 and got the 6. Can a lighter partner ever make a pair cost more?
9. Once those two are paired, what problem is left?
10. How do you find the heaviest item left on each side quickly? Show `walk`, then step through it.
11. What goes wrong if you skip the sorting? Show `as-given`, then step through it.

## Traps

- **Pairing in input order.** Ask: "What did the heaviest item free?" Let them run `unsorted-trap`.
- **Heaviest with lightest.** Ask: "Which item is free beside the heaviest, and is it the one you would choose?" Let them run `example-1`.
- **Sorting only one category.** Ask: "If one list is in order and the other isn't, do the positions still match up?" Let them run `example-4`.
- **Forgetting the count check.** Ask: "Who is left over when one category has more items?" Let them run `example-2`.
- **Adding the smaller weight.** Ask: "Which item does a pair pay for?" Let them run `single-pair`.
- **A 32-bit total.** Ask: "How large can the total get with fifty thousand pairs at the limit?" Let them run `equal-large`.

## Prerequisites

- Sorting a list of numbers.
- Saying why a greedy step is safe, at least informally.
