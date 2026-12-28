## Link every house to its colony

The target may be in the next colony, yet the best route can go through a far one first. A secret path can jump ahead, and a boundary step can bring us back. So we can't tell a house's time from its position.

What helps is that every move costs the same, 1 second. Search outward from the start: first every house 1 second away, then every house 2 seconds away, and so on. The first time we reach a house is then the fastest way to it. This is breadth-first search, or BFS. It keeps the houses to visit in a queue, a line where the first in is the first out.

The simplest version gives every house a full list of its moves: all the other houses in its colony, its boundary steps, and its secret paths. The code numbers the houses in one line, so house `h` of colony `c` is `c × houses + h`.

The picture below runs this on the fourth example. Watch the blue row: colony 0 is gone through again and again.

<figure data-figure="relist"></figure>

The answer is right, but each house lists its whole colony. With 100 houses in a colony, that is 9,900 teleports for one colony, and almost 10 million for 1,000 colonies. For `C` colonies, `H` houses in each and `P` paths, the time and space are O(C × H² + P).

## Open each colony once

The first house taken in a colony, at `d` seconds, gives every other house there a time of `d + 1` or less. Any other house of that colony is taken later, so its time is `d` or more. Teleporting from it would arrive at `d + 1` or later. That can't improve anything.

So the first house taken opens the colony: it lists all the houses there. Every later house skips the teleports. It still tries its own secret paths and boundary steps, because no other house has those.

The picture below runs this on the same example. Compare the counts with the ones above: once a colony is open, its houses list almost nothing.

<figure data-figure="open-once"></figure>

### Why the first arrival is the fastest

Houses leave the queue in order of seconds. A house taken at `d` seconds adds houses at `d + 1`, and they go behind everything already waiting. So when the target is taken, every house with a smaller time has already been tried. No shorter route is left.

Skipping teleports doesn't change this. Every house we skip already has a time at least as good.

### Three near misses

**Allowing boundary steps forward only.** In the example, the best route steps back from colony 2 to colony 1. With two colonies of two houses, take house 0 of colony 1 as the start and house 1 of colony 0 as the target. One step back is enough, but a forward-only search never arrives.

**Skipping a later house completely.** Only its teleports are useless. In the first example, the secret path starts at the last house of colony 0. Skip that house once its colony is open, and the search never gets out.

**Walking a secret path backwards.** Take the same two colonies, with one path from house 0 of colony 0 to house 1 of colony 1. Going from the path's end to its start takes 3 seconds, not 1.

### Cost

Each house is taken at most once. Each colony is opened once, which lists `H` houses. Each secret path is tried at most once. That makes the time O(C × H + P). The times, the queue and the stored paths take O(C × H + P) space.
