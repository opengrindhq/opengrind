## Sweep each moment until nothing changes

Sort the meetings by time. Take one moment at a time. For that moment, go through its meetings: whenever exactly one of the two people knows the secret, tell the other. Repeat the sweep over that moment's meetings until a full sweep tells nobody anything new. Then move to the next moment.

This is correct, because a sweep can pass the secret along one link of a chain, and repeating the sweep finishes the chain. But a chain of length `m` at one moment needs about `m` sweeps, so in the worst case the work is O(m^2) time, with O(n + m) space.

## Spread within each moment

Sort the meetings by time and split them into groups that share a moment. Within a group, build a small graph from its meetings. Start a search from every person in that graph who already knows the secret, and mark each new person the search reaches. Those people now know it too, and they can pass it on to others in the same group.

Walk through example two: `n = 4`, meetings `[2,3,1]` and `[1,2,1]`, first person `1`. At time 1, the group holds both meetings. The graph has 1 connected to 2, and 2 connected to 3. The search starts at person 1, who knows. It marks 2, then 3. Everyone who knows the secret is then 0, 1, 2 and 3.

Each meeting is put into a group once and visited a constant number of times. Sorting costs O(m log m), so the whole method is O(m log m + n) time and O(n + m) space.
