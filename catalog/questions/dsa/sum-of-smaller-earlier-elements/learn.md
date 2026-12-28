## Pattern

Sums over smaller values that keep changing: go through the list in order, store each value by its rank, and let a Fenwick tree keep the sums quick to read and to change.

## Key insight

If each building is stored only after its own sum is worked out, everything stored is earlier. Then "strictly less" means every rank below this one. A few blocks of ranks, added up, give that sum.

## Questions that lead there

1. Show `question`. Which earlier buildings go into the marked building's sum? Why not the other 7?
2. How would you find every sum with no cleverness at all? Show `look-back`, then step through it.
3. How many checks is that for 100,000 buildings?
4. Suppose you store each building once its sum is done. Which part of the rule is then taken care of?
5. Resistances go up to a billion. Does the sum need the gaps between them, or only their order?
6. Show `blocks` with the ranks only. Which columns does "less than 8" mean?
7. With one total per rank, storing is one step. How many steps can a sum take? What if some sums were ready-made?
8. Show the ranks each block covers. How many does block 4 cover, and why does block 3 cover only one?
9. Which blocks add up to ranks 1 to 3? Now show the blocks one sum reads. Then ask which blocks change when a 5 is stored, and show them.
10. Show `read-blocks`, then step through it. At the second 7, where is the first 7 stored, and why isn't it read?

## Traps

- **Adding equal resistances.** Ask which rank the sum should stop at. Let them run `equal-counts-trap`.
- **Forgetting the modulo.** Ask how large a sum over 100,000 buildings can get. Let them run `sum-wraps`.
- **Using the resistance itself as the block number.** Ask how many blocks a resistance of a billion would need. Let them run `wide-gaps`.
- **Numbering ranks from 0.** Ask what the smallest set power of two in 0 is, and where the update goes next. Let them run `single-building`.

## Prerequisites

- Prefix sums: the total of everything up to a point.
- Sorting, and removing repeats.
- Writing a small number as a sum of powers of two.
