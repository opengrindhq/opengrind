## Count the runs with a set and a flag

Put `nums` in a hash set so each lookup is quick. Then walk the list once, from the head. The wanted values come in runs: a run is a stretch of nodes whose values are all in `nums`, one after another in the list. Each run is one component, so count each run once, at its first node.

A flag remembers whether the node before was wanted. When a wanted node arrives and the flag is off, a new run starts, so add one. When a node is not wanted, clear the flag. Nodes inside a run leave the count alone.

On the first example, `head = [4, 0, 2, 1, 3]` and `nums = [0, 2, 3]`:

| Node | Wanted? | Flag before | Count after |
|---|---|---|---|
| 4 | no | off | 0 |
| 0 | yes, starts a run | off | 1 |
| 2 | yes, same run | on | 1 |
| 1 | no | on | 1 |
| 3 | yes, starts a run | off | 2 |

Time: one pass over the list, so O(n) with a constant-time lookup per node. Space: O(m) for the set, where m is the length of `nums`.

A version that checks each node against `nums` as a plain list walks the same way, but each lookup scans the whole of `nums`, so its time is O(n * m). At these limits it still finishes, but the set is the version to write, because the scan cost grows with both lengths.
