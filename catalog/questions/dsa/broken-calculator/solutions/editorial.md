## Search every value

Treat each number the display can show as a node. From a number, doubling and subtracting one are the two edges. A breadth-first search from the start value tries all presses of one, then two, then three, and so on. The first time it reaches the target, it has the fewest presses.

The search has to stop somewhere, so this version never goes below 0 or above twice the larger input. That is a safe limit, because a route that climbs far past both numbers cannot be shorter. But the number of values grows with the target, which can be a billion here. The search is correct on small inputs and far too slow on large ones: O(max(start, target)) time and space.

## Work backwards from the target

Think about the presses in reverse. Only one reverse step is ever sensible at each target.

- If the target is odd, the last press must have been a subtraction, so the number before it was the target plus one. Doubling always gives an even number.
- If the target is even, the last press could have been a double, so the number before it was the target halved. Halving is never worse than adding one here, because it brings the target closer to the start.

Keep going while the target is above the start. When it is no bigger than the start, the presses still needed are all subtractions, so add the gap between them.

On the example `start = 6`, `target = 100`:

| Target now | Step | Presses so far |
|---|---|---|
| 100 | even, halve | 1 |
| 50 | even, halve | 2 |
| 25 | odd, add 1 | 3 |
| 26 | even, halve | 4 |
| 13 | odd, add 1 | 5 |
| 14 | even, halve | 6 |
| 7 | odd, add 1 | 7 |
| 8 | even, halve to 4 | 8 |

The target is now 4, which is below the start of 6. Add the gap of 2, for 8 + 2 = 10 presses in all.

The loop runs about as many times as the target can be halved, so the work is O(log target) time and O(1) space.
