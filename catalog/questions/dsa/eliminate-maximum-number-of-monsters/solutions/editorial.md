## Shoot the soonest each minute

You have one shot a minute, and every monster gets in at its own time. Hit one too early, and another may get in while you do it.

First, turn each distance and speed into a time. A monster 9 km away at 4 km per minute arrives after 2.25 minutes. It is still outside at minute 2, so the shots at minutes 0, 1 and 2 can hit it. The shot at minute 3 can't. So we round the arrival up, to 3.

The picture below does this for the fourth example. A blue cell is a minute when a shot could still hit that monster.

<figure data-figure="arrivals"></figure>

Rounding up covers a tie too. A monster that arrives at exactly minute 4 can't be hit at minute 4, so its last blue cell is minute 3.

Now play the game. At each minute, look through the monsters still alive and find the one that arrives soonest. If it is already in, the game is over. Otherwise shoot it. Watch the marker move right, one shot in each column.

<figure data-figure="nearest"></figure>

The answer is 4. Monster 3 could still be hit at minute 4, but the game has already ended.

This gives the right answer, as the next part shows. But every shot reads the whole list of monsters left. With 100,000 monsters that is about 5 billion checks. The time is O(n²), and the space is O(n) for the arrivals and the list.

## Sort the arrival minutes

Shooting the soonest arrival first never costs anything. Take any plan that does the opposite for two monsters, and trade their shots.

<figure data-figure="swap"></figure>

The monster that arrives later can wait for any shot the other one could. Both are still hit, so trading never makes a plan worse. Keep trading, and the plan ends up in order of arrival.

That order is the same for the whole game, so there is no need to search for the soonest monster each minute. Sort the arrivals once. Shot number `k`, counting from 0, is fired at minute `k` and goes to the monster at position `k`. It hits when `arrival > k`.

The picture below walks down the sorted rows. Each hit uses up one minute, so that column is crossed out for everyone below. Look at the fifth row: every blue cell it had is gone.

<figure data-figure="walk"></figure>

This way of working, always taking the choice that is most urgent, is called a greedy algorithm.

### Why no other order does better

Say shot `k` is the first one that comes too late. Then the monster at position `k` and the `k` before it are all in by minute `k`. That makes `k + 1` monsters, and only `k` shots come before minute `k`. One of them gets through in any order, so `k` is the most you can destroy.

### Where it goes wrong

- **Rounding down.** One monster at distance 1 and speed 2 arrives after half a minute. The shot at minute 0 hits it, so the answer is 1. Rounding down puts its arrival at 0 and returns 0. The test `half-minute` catches this.
- **Keeping the list order.** In `listed-late`, the first monster arrives at minute 4 and the second at minute 1. List order returns 1, but the answer is 2.
- **Counting a tie as a hit.** The game ends before a shot at the same instant. Checking `arrival >= k` returns 3 on the second example, where the answer is 2.

### Cost

Working out the arrivals is one pass. Sorting them takes O(n log n) time, and the walk after it is one more pass. So the total is O(n log n) time. The list of arrivals takes O(n) space.
