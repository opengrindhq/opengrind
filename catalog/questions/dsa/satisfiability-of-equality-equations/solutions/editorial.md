## Relabel letters until nothing changes

Give each of the 26 letters its own label. Go through the == equations: when two letters have different labels, change every letter carrying one label to the other. Keep making passes until a full pass changes nothing. Then check each != equation: its two letters must have different labels. Every pass that goes on merges at least one pair of labels, and there are at most 25 merges, so there are at most 26 passes and the work is O(26 * n) time and O(26) space. It's correct, but each pass rescans every equation.

## Union-find

Keep a parent for each letter, starting with itself. For each == equation, join the two letters' groups by pointing one group's root at the other's. Joining never splits a group, so once all == equations are read, two letters are in one group exactly when they must be equal. Then check each != equation: if its two letters share a root, the answer is false. Path halving keeps the chains short, so this runs in nearly O(n) time and O(26) space.

Walkthrough on example 2, `["a!=b", "b==c", "c==a"]`. Reading the == equations joins b with c, then c with a. Now a, b and c all share one root. The != equation for a and b finds the same root on both sides, so the answer is false.
