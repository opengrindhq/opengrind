Houses stand along a straight street, each at a whole-number position. `houses[i]` is the position of house `i`. The positions are all different and come in any order.

You have `k` mailboxes to place on the street, each at a whole-number position of your choice. A mailbox may share a spot with a house. The people in each house walk to their nearest mailbox, and the walk is the distance between the two positions.

Place the mailboxes so that the total walk, summed over all the houses, is as small as possible. Return that smallest total.

<figure data-figure="question"></figure>

## Constraints

- `1 <= k <= houses.length <= 100`
- `1 <= houses[i] <= 10^4`
- All the values in `houses` are different.
