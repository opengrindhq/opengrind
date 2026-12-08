## Step by step

Let the ants walk. Each second, move every ant one unit. An ant that reaches the end it faces falls off, and the current second is its fall time. Keep going until no ants remain. The last recorded second is the answer.

Ants that meet turn around, but this simulation does not need to model the turns. The ants are identical, so the set of positions at every second is the same as if they had passed straight through each other. Simulation is correct, but each second touches every ant still on the plank. With up to ten thousand ants and up to ten thousand seconds, that is O(n * ants) time, and O(ants) space.

## Largest distance to the edge each ant walks towards

Because the ants can be treated as passing through each other, each one is a ghost that walks in a straight line. A left walker at position `x` reaches the left end after `x` seconds. A right walker at position `x` reaches the right end after `n - x` seconds. The last ant to fall is the ghost with the largest of these times, so the answer is the maximum over all ants. Time is O(n), space O(1).

On the first example, `n = 6`, left walkers at 1 and 5, right walker at 2: the ghosts take 1 and 5 seconds to reach the left end, and the right walker takes 6 - 2 = 4 seconds to reach the right end. The largest is 5, the answer.
