## Pattern

Fix the middle window, then find the best window on each side of it. The sides can be prepared once for every position.

## Key insight

Once the middle window is fixed, its left and right choices do not interact. So the best window on the left of each position, and on the right of each position, can each be recorded in one pass. Then every middle window is a quick lookup.

## Questions that lead there

1. Write the brute force as three nested loops. How many triples is that for 20,000 numbers?
2. If the middle window is fixed, what limits the choice on its left? On its right?
3. The two sides do not depend on each other. What can you prepare once for all positions?
4. How do you get the sum of any window quickly?
5. When two windows tie, which one does the rule ask you to keep? Does your scan direction matter?

## Traps

- **Taking the biggest window first.** Ask: what does the biggest window block? Let them run `greedy-middle-trap`.
- **Keeping the later start on a tie.** Ask which start the dictionary rule wants when two windows tie. Let them run `rightmost-tie-trap`.
- **Keeping the later start on the right side.** Scanning backward with a strict comparison keeps the later start on a tie. Let them run `right-tie-trap`.

## Prerequisites

- Prefix sums, and sums of fixed-length windows.
- A single pass that keeps the best value seen so far.
