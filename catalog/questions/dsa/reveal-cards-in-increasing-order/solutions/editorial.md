## Reveal with a plain list

Work out where each card has to go. Keep the positions `0` to `n - 1` in a list, and deal the sorted values out in order. Each value goes to the first position still in the list, and that position is removed. Then the next position moves to the end of the list, which is what happens when the routine moves a card to the bottom of the deck.

Each step removes from the front of a list, which costs O(n), and there are `n` steps. That is O(n²) time and O(n) space. At 1,000 cards it is quick enough, though it does more work than it needs to.

## Reveal positions with a queue

The reveal routine only cares about where each card sits, not what it is. So run the routine on positions instead of values. Put the positions in a queue. For each sorted value in turn, take the front position and give it the value. Then, if positions remain, move the next front position to the back of the queue.

The positions come out of the queue in exactly the order the cards would be revealed, so the sorted values land in the right places. Sorting takes O(n log n), and the queue work takes O(n) with each step taking constant time. The total is O(n log n) time and O(n) space.

Walking through `[6, 2, 9, 4]`. The sorted values are `2, 4, 6, 9`.

- Queue `0 1 2 3`. The value 2 goes to position 0. Move position 1 to the back: queue `2 3 1`.
- Queue `2 3 1`. The value 4 goes to position 2. Move position 3 to the back: queue `1 3`.
- Queue `1 3`. The value 6 goes to position 1. Move position 3 to the back: queue `3`.
- Queue `3`. The value 9 goes to position 3. The queue is empty.

The answer is `[2, 6, 4, 9]`.
