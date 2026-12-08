## Pattern

Two separate connectivity checks that share some edges, combined with a count of what must be kept.

## Key insight

Each vehicle type needs its own spanning tree of `n - 1` roads. A type 3 road can sit in both trees, but only if it doesn't form a cycle among the type 3 roads. So keep the type 3 roads as a spanning forest first. Every other road you keep is needed for exactly one vehicle type.

## Questions that lead there

1. If one vehicle type had its own roads only, how many roads would a set of n cities need to stay connected?
2. If one road can serve both vehicle types, how many roads can the two trees share at most?
3. Which roads are the only candidates for sharing?
4. Once the shared roads are chosen, what is left to add for each vehicle type?
5. What should happen when a vehicle type can't reach every city?

## Traps

- **Counting two full trees.** Ask whether one type 3 road can count toward both trees. Let them run `all-type3-k4`.
- **Skipping the reachability check.** Ask what the answer is when a city can't be reached. Let them run `unreachable-path`.
- **Ignoring the shared roads.** Ask which roads the two trees could share. Let them run `shared-roads-trap`.

## Prerequisites

- Connected components and spanning trees.
- A disjoint set with path halving, at least informally.
