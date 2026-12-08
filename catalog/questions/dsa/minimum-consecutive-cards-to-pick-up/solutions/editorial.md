## Scan from each start

For each starting card, move right one card at a time, remembering the values you have seen. The first card whose value is already in that set closes a matching pair, and the run from the start to that card is the shortest one that starts there. Keep the shortest run over all starts. This is correct, but each start can scan up to n cards, so the time is O(n²) in the worst case. With 100,000 cards that is too slow when the matching pair is far away or absent.

## Remember the last position

Walk the cards once, from left to right, and keep a table: for each value, the position where it last appeared. When a card matches a value already in the table, the run from that earlier position to the current card holds a matching pair. Measure it, keep the shortest, and then update the table to the current position.

Why the last position and not the first? A card at the end of the array is closest to the copy of its value that came most recently. Any earlier copy gives a longer run. So only the most recent copy can produce the shortest run ending at each card.

Walkthrough on example 1: `cards = [7, 2, 9, 2, 7, 4]`, with positions counted from 0.

| Position | Value | Last position of that value | Run length | Best so far |
|---|---|---|---|---|
| 0 | 7 | none | | |
| 1 | 2 | none | | |
| 2 | 9 | none | | |
| 3 | 2 | 1 | 3 | 3 |
| 4 | 7 | 0 | 5 | 3 |
| 5 | 4 | none | | 3 |

The best run is 3, from position 1 to position 3. The answer is 3.

Each card is read once and each table lookup is constant time, so the time is O(n), and the table takes O(n) space.
