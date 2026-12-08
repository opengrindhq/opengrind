## Pattern

Sort the list, then pair from both ends inward.

## Key insight

Whoever is weakest must be partnered with whoever is strongest, because the team total is fixed: any other partner would make the total too small or too large for the strongest player's team. So every team's total is the smallest skill plus the largest. Once those two are paired, the same argument applies to what is left.

## Questions that lead there

1. Every team has the same total. Can you work out that total from the list?
2. The weakest player needs a partner. What skill must that partner have?
3. Now the strongest player. What must their partner be, and how does that compare with the weakest player's partner?
4. After those two teams are made, what is left, and is the question still the same?
5. Does the order of the original list matter once you know the pairs?

## Traps

- **Pairing neighbours.** Ask: "After sorting, are the first two skills really partners? Add them up." Let them run `adjacent-trap`.
- **Forgetting that the split can fail.** Ask: "What should happen when a team's total is wrong?" Let them run `no-split-odd-total`.

## Prerequisites

- Sorting a list and reading it from both ends.
- Arguing that swapping equal partners changes nothing.
