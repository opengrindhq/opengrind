## Simulate every turn

Every pick costs the children still waiting a point. So it matters whom you pick, and also when.

The simplest plan is to play the game. On each turn, look at everyone still waiting and pick the happiest child. Collect that child's happiness, then lower all the others by 1. We count the turns from 0, as the code does.

The picture below plays the first example. Watch the column that starts at 2: it runs out and stays at 0.

<figure data-figure="simulate"></figure>

The total is right, as the next part shows. But every turn reads and lowers every child still waiting. With 200,000 children and as many turns, that is about 20 billion looks. The time is O(k × n), and the space is O(n) for the copy of the values.

## Sort once, then subtract the turn

Why pick the happiest first? Everyone still waiting loses 1 a turn, which looks the same for all. The difference is at 0. A child with fewer points runs out first, and then waiting costs it nothing more.

<figure data-figure="wait"></figure>

So a less happy child never loses more by waiting than a happier one. Take any plan and trade turns until the happier children come first. No trade makes the total smaller. If neither child reaches 0, the total stays the same.

The last grid covers who gets picked at all. A happier child who was left out can take a less happy one's turn, and is worth at least as much there. So the `k` largest values, from largest to smallest, always give a best plan.

That order never changes during the game. Everyone waiting loses 1 together, so the happiest child stays the happiest. We can sort once, and there is no need to lower anyone. The child picked on turn `t` has waited `t` turns, so it is worth `max(happiness - t, 0)`.

<figure data-figure="walk"></figure>

The picks are worth 9, 6 and 3, the same as in the simulation. Taking the best choice now, because it can never hurt later, is called a greedy algorithm.

### Where it goes wrong

- **Forgetting to stop at 0.** The picture below runs the test `no-floor-trap`, where the answer is 4. Plain subtraction makes the last child worth -1 and returns 3.

<figure data-figure="floor"></figure>

- **Forgetting the wait.** With 4, 4, 4 and three picks, adding the values as they are gives 12. The children are really worth 4, 3 and 2, so the answer is 9. The test is `ignore-decrement-trap`.
- **Sorting the wrong way round.** In `increasing-six`, the first three of 1, 2, 3, 4, 5, 6 give only 3. The largest three give 12.
- **Using a 32-bit total.** One value fits, but the sum of 200,000 of them does not. Use a 64-bit total in C++ and Java.

### Cost

Sorting takes O(n log n) time. The walk after it is one step per pick, which adds O(k). The sorted copy takes O(n) space.
