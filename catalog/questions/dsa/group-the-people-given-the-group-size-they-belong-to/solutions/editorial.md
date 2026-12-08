## Scan forward for matching people

Go through the people in order. When you reach someone not yet placed, start a group with them. Then scan forward for other unplaced people who asked for the same size, and add them until the group is full. Everyone before the current person is already placed, so only the people after it need checking.

Each scan looks at up to `n` people, and there are up to `n` groups, so this is O(n²) time and O(n) space. With at most 500 people that is at most 250,000 comparisons, which is quick enough at these limits.

## Keep a pile for each size

Keep one pile for each size, holding the people who asked for that size and are still waiting. Go through the people once. Add each person to the pile for their size. As soon as a pile holds as many people as its size, those people form a complete group. Record the group and start that pile again.

Every person joins a pile once, and a pile becomes a group the moment it is full, so this is O(n) time and O(n) space.

Walking through `[1, 2, 2]`:

- Person 0 asks for a size of 1. Their pile is `[0]`, which is full, so `[0]` is the first group.
- Person 1 asks for a size of 2. Their pile is `[1]`, which is not yet full.
- Person 2 asks for a size of 2. The pile becomes `[1, 2]`, which is full, so `[1, 2]` is the second group.

The answer is `[[0], [1, 2]]`.
