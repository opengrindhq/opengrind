# Android Unlock Patterns

## Memoised search over used dots

Start from each of the nine dots and extend the pattern one dot at a time. A move to a new dot is allowed unless the straight line to it passes over an unused dot. Every pattern of every length is reached this way, so the count is the number of paths that stay within the length range.

The key fact is that the number of ways to finish a pattern depends only on which dots are already used and which dot the pattern is on. The order of the earlier dots does not matter. So the search stores, for each pair of used set and current dot, how many ways there are to add each number of further dots. A set of used dots is a nine-bit number, so there are at most 512 sets, and at most 9 current dots for each.

Take the pattern that starts at dot 1. From 1, dot 2 is reachable directly, and dot 3 is not, since the line 1 to 3 passes over dot 2 while it is unused. Once 2 is used, the move from 1 to 3 is allowed. The same check, made from every state, gives the full count for each length.

Each stored state does up to nine checks and additions, and there are at most 512 * 9 states, so the whole search takes a few tens of thousands of steps. The table is the only extra memory.
