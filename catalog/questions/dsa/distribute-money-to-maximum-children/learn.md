## Pattern

Greedy distribution with fixed unit upgrades and remainder boundary rules.

## Key insight

Distribute the mandatory 1 dollar per child first, reducing the problem to handing out bundles of 7 dollars. The remaining money determines whether everyone can keep 8, or whether excess funds or forbidden totals (4 dollars) force an 8-dollar child to be modified.

## Questions that lead there

1. What is the minimum money needed so that everyone has at least 1 dollar?
2. If everyone already has 1 dollar, how much more does a child need to reach 8 dollars?
3. What happens to the answer if you have more than enough money to give everyone 8 dollars?
4. When one child is left with 4 dollars, where can the forbidden money be moved?

## Traps

- **Ignoring the 4-dollar prohibition.** Leaving the last child with 1 + 3 = 4 dollars fails `four-dollar-trap`.
- **Assuming extra money can be discarded.** When `money > 8 * children`, the surplus money must be added to someone, failing `excess-money`.
- **Not checking if any distribution is possible.** Having fewer dollars than children fails `cannot-give-one`.

## Prerequisites

- Integer division and modulo arithmetic.
- Edge case analysis for greedy constraints.
