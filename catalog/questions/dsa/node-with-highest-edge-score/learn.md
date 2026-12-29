## Pattern

Add each item to the total of the group it belongs to, in one pass. Then read the totals. Here the group is the node an arrow ends at, so the total is a sum over that node's incoming edges.

## Key insight

An arrow ends at exactly one node, so its label belongs to exactly one score. Reading each arrow once and adding its label where it ends fills in every score.

## Questions that lead there

1. Show `question`. What does node 0 score, and which node ties with it?
2. How would you score just one node, using only the list? Show `node-by-node`, then step through it.
3. How many reads did six nodes take? What about 100,000 nodes?
4. Look down one column of that grid. How many of its cells are green, and why can't there be two?
5. So if you read just one arrow, which score changes, and by how much?
6. What do you need to keep so that every arrow is read only once? Show `arrow-by-arrow`, then step through it.
7. The scores are final. How do you find the answer? Show `pick-highest`, then step through it.
8. Why did the best not move at the last step, when the scores were equal?
9. What would happen if it moved on a tie? Show `later-tie`, then step through it.

## Traps

- **Moving the best on a tie.** Ask: "Two nodes score the same. Which one does your scan keep?" Let them run `tie-trap`.
- **Counting arrows instead of adding labels.** Ask what an arrow from node 3 adds, and what one from node 0 adds. Let them run `two-pairs`, where every node has one arrow coming in.
- **Adding at the wrong end of the arrow.** Ask: "Node 4 points at node 0. Whose score grows, and by how much?" Let them run `example-2`.
- **Scores in 32-bit integers.** Ask how large a score gets when 99,999 nodes point at the same one. It is close to 5 billion, past the 2.1 billion limit. The tests don't catch this one, so ask for the type of the scores in C++ or Java.

## Prerequisites

- Lists indexed by label.
- Keeping the largest value seen in a single pass.
