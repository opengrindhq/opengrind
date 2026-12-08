You are given a list `downloads` with the memory size of each document download, and a list `games` with the memory size of each game. The machine has `capacity` memory.

Every entry is its own item, identified by its position, so two entries with the same size are two different items.

A choice is one of three shapes: one download alone, one game alone, or one download together with one game. The total of a choice is the sum of the memory used by its items. A choice is valid when its total is at most `capacity`.

Find the largest total of any valid choice. Return how many valid choices reach exactly that total. If no item fits on its own, return 0.

## Constraints

- `1 <= len(downloads) <= 10^5`
- `1 <= len(games) <= 10^5`
- `1 <= downloads[i] <= 10^9` and `1 <= games[j] <= 10^9`
- `1 <= capacity <= 10^9`
- The answer can be larger than a 32-bit integer, so return a 64-bit value.
