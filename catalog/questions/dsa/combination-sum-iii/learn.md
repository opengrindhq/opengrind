## Pattern

Backtracking over the digits in increasing order, with a fixed number of picks and a sum to reach.

## Key insight

If only a bigger digit may come next, no digit repeats and each set is built in one order. And once the next digit is more than the sum still needed, every digit after it is too. So one comparison rules out all of them.

## Questions that lead there

1. Show `question`. Which two rules must a set meet before it can be returned?
2. How would you find the answer with no cleverness at all? Show `every-set`, then step through it.
3. In that picture, when do we first know that a set's total is wrong?
4. Are [1, 4] and [4, 1] two answers? What rule on the next digit makes sure we build only one of them?
5. After some picks, what do you need to know to carry on?
6. You took 3 and still need 2. Which digits may come next, and do any of them fit?
7. Show `increasing`, then step through it. Why can the rest of a row be crossed out without adding anything up?
8. At the last step nothing more is needed after taking 5. Why isn't [5] kept?
9. What if the next pick could start at the digit just taken? Show `repeated-digit`, then step through it.
10. How does the same search handle a bigger `k`?

## Traps

- **Letting a digit repeat.** Ask: "Where should the next pick start, after you take a 2?" Let them run `pair-of-four`.
- **Forgetting the size.** Ask: "4 and 8 add up to 12. Is that an answer when k is 3?" Let them run `triples-sum-twelve`.
- **Stopping at eight.** Ask which digits are allowed, and which one the loop tries last. Let them run `pair-of-seventeen`.
- **Saving the set itself.** Ask: "You take the last digit back after saving. What happens to the saved set?" Let them run `example-1`.

## Prerequisites

- Recursion with a choice at each step, undone before the next choice.
- Copying a list, so that later changes don't reach the copy.
