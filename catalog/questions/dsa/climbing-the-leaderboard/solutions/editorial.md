## Count the higher scores for each round

For each game score, look at the whole board and collect the different scores above it. The rank is that number plus one. Repeats on the board count once, because tied players share a rank. This is correct, but it walks the board again for every round: `O(N * M)` time, with up to 10,000 board entries and 1,000 rounds, and `O(N)` space for the set. At these limits that is about ten million steps, so it is a fair first answer.

## Walk both sorted lists

Two facts make one pass enough. The game scores only rise, so the number of higher scores can only fall. And the board is sorted, so the scores above any value always sit at the front.

First remove repeats from the board, keeping one copy of each score, highest first. Then keep a cut point, starting just past the last entry. For each game score, move the cut point toward the front while the entry just before it is at or below the score. The rank is the cut point plus one.

Walk through example 1. The board 90, 90, 70, 65, 65, 30, 12 becomes 90, 70, 65, 30, 12, and the cut point starts at 5.

- Score 8: the entry before the cut is 12, which is above 8. The cut stays at 5. Rank 6.
- Score 30: 12 is at or below 30, so the cut moves to 4. Then 30 is also at or below 30, so it moves to 3. The entry before it, 65, is above 30. Rank 4.
- Score 65: 65 is at or below 65, so the cut moves to 2. The entry before it, 70, is above. Rank 3.
- Score 95: 70 and then 90 are at or below 95, so the cut moves to 0. Rank 1.

Each move passes an entry for good, so there are at most N moves in total. That gives `O(N + M)` time and `O(N)` space for the distinct list.
