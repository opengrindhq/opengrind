## Explore every reachable string

Start from `s`. Each pair is a trade you may make, so apply every allowed trade to every string you have reached, and keep a set of strings already seen. The answer is the smallest string in that set. This is correct, because the answer is always reachable. The trouble is the count: a group of ten different letters already has 10! (3,628,800) arrangements, and a group of 100,000 positions is hopeless. Time and space grow with the number of reachable strings.

## Group the positions, then sort each group

Two positions that can trade are in the same group. Find the groups with union-find: start each position on its own, and for each pair join the two groups. Trades along connected pairs can move a letter across the whole group, one step at a time, so any arrangement of the group's letters is reachable. The smallest arrangement puts the letters in sorted order. So, for each group, collect its letters, sort them, and place them into the group's positions from left to right.

Time is O(n log n) for the sorting plus a near-linear pass over the pairs. Space is O(n).

Walkthrough on `s = "qrsp"` with pairs `[0, 2]` and `[1, 3]`. Positions 0 and 2 form one group, holding `q` and `s`. Positions 1 and 3 form another, holding `r` and `p`. Sorting each group gives `q, s` and `p, r`. Put them back in position order: position 0 gets `q`, position 1 gets `p`, position 2 gets `s`, and position 3 gets `r`. The answer is `qpsr`.
