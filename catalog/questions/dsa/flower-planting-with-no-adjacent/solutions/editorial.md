## Plant in order with the lowest free type

Plant the gardens in order from 1 to n. For each garden, look at its neighbours that are already planted, and give the garden the lowest of the four types that none of them has. Every path is recorded in both directions, so each garden sees all of its neighbours.

This never gets stuck. Each garden has at most three paths, so at most three types can be blocked, and at least one of the four types is always free. Every path is checked when its later garden is planted, so the finished planting has no two joined gardens with the same type.

Walk through example 1, with n = 4 and paths 1–4 and 2–3:

- Garden 1 has no planted neighbours, so it takes type 1.
- Garden 2 has no planted neighbours, since garden 3 comes later, so it takes type 1.
- Garden 3 has neighbour 2, which is type 1, so it takes type 2.
- Garden 4 has neighbour 1, which is type 1, so it takes type 2.

The planting is 1, 1, 2, 2. Each path joins gardens of different types.

Building the neighbour lists takes O(n + m) time, where m is the number of paths. Each garden then looks at at most three neighbours and at most four types, which is constant work. The total is O(n + m) time and space.
