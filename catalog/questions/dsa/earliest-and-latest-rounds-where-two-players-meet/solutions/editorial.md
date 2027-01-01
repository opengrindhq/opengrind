## Play out every result

We know how the two chosen players do: they win until they meet. We don't know who else goes on. That decides where our two stand in the next row, and so when they are paired.

The simplest way is to try everything. Keep the whole row of players. A game with one of our two in it has a known winner. A game between two others can go either way, so try both results. Every mix of results gives one next row. Carry on from each until our two are paired, and keep the smallest and largest round.

The picture below plays out the first example. Call a game between two others an open game. Watch the four rows that round 1 can leave.

<figure data-figure="every-result"></figure>

It is correct, because every possible tournament is played. But each open game doubles the work. Round 1 has about `n / 2` games, the next about `n / 4`, and so on. In total that stays below `n`, so the time is O(2^n). With 28 players it can build more than 600,000 rows. Only one branch is held at a time, and its rows halve in size, so the space is O(n).

## Track the two chosen positions

Look at the tree again. Three of its branches end in the same row. And the names of the other players never mattered, only where our two stood.

So keep three numbers: the size of the row, and the places of our two. Now we need their places in the next row. A chosen player's next place is one more than the number of players who go on in front of them.

That makes each winner simple. There are three cases:

- In front of both: our two each stand one place further back.
- Between them: only the second stands one place further back.
- Behind both: nothing changes.

If nobody else went on, our two would stand in places 1 and 2. Start there and take the games one by one. A game between two others can push in two ways, so keep both. The picture below does this for the first example. Its first four steps are round 1, and the rest are the smaller rows that come after.

<figure data-figure="pushes"></figure>

Each pair of places is now a smaller question of the same kind. Solve it, and add one for this round. The answer depends only on the three numbers, so store it. When the same row comes up again, read the stored answer. Storing answers like this is called memoization.

The picture below runs the fourth example, with 9 players. Watch for the orange box, which is read and not solved again.

<figure data-figure="places"></figure>

### Why nothing is missed

Each game between two others is decided on its own. So every mix of pushes can really happen, and the list of pairs holds all of them. The earliest round takes the smallest answer among them, and the latest takes the largest.

Two fixed tournaments are not enough. Suppose the front player wins every open game, or the back player wins every one. With 8 players and our two at 3 and 5, both first pair them in round 3. Yet round 2 is possible, when one open game goes to the front and the other to the back.

The middle player of an odd row needs care too. They go on without a game, so they still push. With 7 players and our two at 1 and 6, forgetting them gives [3, 3], but the answer is [2, 2].

### Cost

There are at most n² pairs of places in a row of `n`. For each, we go through `n / 2` games and a list of at most n² pairs. That is O(n^5) time. Later rows are half the size, so they add little. Stored answers have three numbers in their key, so O(n³) space is a safe limit. In practice it is far smaller: with 28 players, no start needs more than 68 stored rows.
