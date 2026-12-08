## Trade one step at a time

Drink the starting bottles. Their empties form a pile. While the pile holds at least `num_exchange` empties, trade that many for one fresh full bottle, drink it, and add its empty back to the pile. Keep the total of bottles drunk.

This replays the trades, so it runs in at most O(num_bottles) time and O(1) space. Each trade shrinks the pile, so the loop ends.

## Count the trades

Each trade takes `num_exchange` empties and returns one new empty after you drink the bottle. So the pile shrinks by `num_exchange - 1` per trade. The pile starts at `num_bottles`, and a trade is possible while the pile is still at least `num_exchange`. That leaves `(num_bottles - 1) // (num_exchange - 1)` trades in total.

The answer is `num_bottles + (num_bottles - 1) // (num_exchange - 1)`: O(1) time, O(1) space.

On the first example, `num_bottles = 6` and `num_exchange = 3`:

| Step | Empties in pile | Action | Drunk so far |
|---|---|---|---|
| Start | 6 | drink the 6 bottles | 6 |
| Trade 1 | 6 | trade 3 empties, drink 1 new bottle | 7 |
| Trade 2 | 4 | trade 3 empties, drink 1 new bottle | 8 |

After trade 2 the pile holds 2 empties, fewer than 3, so there are no more trades. The formula agrees: `(6 - 1) // 2 = 2` trades, and `6 + 2 = 8`.
