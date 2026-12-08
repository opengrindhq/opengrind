## Merge from every usable starting triplet

Start by dropping every triplet that is above the target in any spot, because a move never lowers a number and such a triplet can never be part of the target. Then, for each remaining triplet in turn, take it as the starting point and merge every remaining triplet into it, one at a time, by taking the larger number in each spot. If the final result equals the target, the answer is true.

This is correct, since the merged result does not depend on the starting point. But each start does a full pass over the usable triplets, so the total is O(n²) time and O(n) space.

## Keep the usable triplets and take their largest values

The same idea needs only one pass. Walk through the triplets, skip any that is over the target in some spot, and keep three running maxima, one for each spot. The largest values among the usable triplets are exactly what a chain of moves can build. The answer is true when those three maxima equal the target. That is O(n) time and O(1) extra space.

On the first example, `triplets = [[1, 2, 4], [3, 1, 1], [2, 2, 1]]` with `target = [3, 2, 4]`, no triplet is above the target in any spot, so all three are kept. The running maxima are 3 in the first spot (from 1, 3 and 2), 2 in the middle spot (from 2, 1 and 2), and 4 in the last spot (from 4, 1 and 1). Together they are `[3, 2, 4]`, which equals the target, so the answer is true.

On the second example, `triplets = [[2, 5, 3], [4, 9, 2]]` with `target = [4, 5, 3]`, the second triplet is dropped because its middle spot is 9, above the target's 5. The only triplet left is `[2, 5, 3]`, whose maxima are `[2, 5, 3]`, which does not equal the target, so the answer is false.
