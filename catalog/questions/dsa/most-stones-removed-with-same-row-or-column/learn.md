## Pattern

Find the groups that stones form when they are linked by a shared row or column, then count the groups.

## Key insight

Inside one group of linked stones, you can remove every stone but one, since the last stone to go has no partner left. Each separate group keeps exactly one stone. So the answer is the number of stones minus the number of groups.

## Questions that lead there

1. If stone A shares a row with stone B, and B shares a column with stone C, can all three be removed except one?
2. How many stones in a group must stay?
3. How would you find out which stones are linked, without checking every pair by eye?
4. Could a row and a column be thought of as places that stones connect through?

## Traps

- **Checking only rows.** Ask: "What about two stones in the same column?" Let them run `column-pair`.
- **Giving row 3 and column 3 the same node.** Ask: "Are a row and a column with the same number the same place?" Let them run `row-column-mixup`.
- **Counting every stone that has a partner.** Ask: "How many stones are left in a pair?" Let them run `row-pair`.

## Prerequisites

- Sets and maps keyed by a row or column number.
- The idea of a group of linked things, and of joining two groups.
