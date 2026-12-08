Houses stand along a straight street, each at a whole-number position. `houses[i]` is the position of house `i`, and all the positions are different.

You have `k` mailboxes to place on the street, each at a whole-number position of your choice. Every house walks to its nearest mailbox, and the walk is the gap between the house and that mailbox.

Place the mailboxes so that the total walk, summed over all the houses, is as small as possible. Return that smallest total.

## Constraints

- `1 <= k <= houses.length <= 100`
- `1 <= houses[i] <= 10^4`
- All the values in `houses` are different.
