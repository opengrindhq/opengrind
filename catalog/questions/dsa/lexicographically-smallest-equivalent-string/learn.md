## Pattern

Group items that are linked through pairs, then replace each item with its group's smallest member.

## Key insight

Equivalence is transitive, so a letter's group is everything reachable through a chain of pairs, not just its direct partners. Once the groups are known, the answer for each letter is the smallest letter in its group.

## Questions that lead there

1. Is a letter equivalent only to the letters it is paired with directly?
2. If a is paired with d, and d with c, what about a and c?
3. How could you find every letter in one group?
4. Which letter from a group should be the answer for all of them?
5. How do you keep track of the groups as the pairs come in?
6. When the groups are joined, which letter should stay the name of the joined group?

## Traps

- **Looking only at direct pairs.** Ask: "Can two letters be equivalent when no single pair contains both?" Let them run `chain-trap`.
- **Naming a group by its first letter.** Ask: "Which letter should be the name of a group containing a and b?" Let them run `root-trap`.
- **Linking letters, not group roots.** Ask: "When c is paired with b and later with a, what happens to the link between c and b?" Let them run `overwrite-link`.

## Prerequisites

- Strings and letters as numbers.
- Grouping items by links, with a graph or a disjoint-set structure.
