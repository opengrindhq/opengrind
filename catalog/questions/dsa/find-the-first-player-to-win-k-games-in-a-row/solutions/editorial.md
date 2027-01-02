## Play every game

The rules are easy to follow. What is hard is that `k` can be a billion, so the games may go on for a very long time.

Start by doing what the question says. Keep the player at the front as `champion`, and count their wins in a row as `streak`. The other players wait in a queue, a line where people leave at the front and join at the back.

In each game, the next waiting player challenges the champion. If the champion wins, add one to the streak. If the challenger wins, they become the champion and their streak is 1, because that game counts. The loser joins the back of the queue.

The picture below plays the fourth example. Watch the row of boxes under the line: it goes back to 1 each time a new player takes the front.

<figure data-figure="every-game"></figure>

The answer is right, because every game is really played. The cost is the problem. Each game takes constant work, but at least `k` games are needed. That is O(n + k) time and O(n) space for the queue. A billion games is far too slow.

## Stop once the outcome is settled

Look again at the last six games in that picture. Player 4 has skill 90, the highest of all. Once they reach the front, every game has the same winner.

So we can stop there. The strongest player can never lose the front, and will get `k` wins however large `k` is. Nobody else has reached `k` yet, or the games would already be over.

The picture below plays the same example with this rule. The players stay in their starting order, and each loser is crossed out.

<figure data-figure="settled"></figure>

Four games settle it. The games that would fill the other five boxes are never played.

### Why the other stop is still needed

It is tempting to return the strongest player at once. But someone weaker may win `k` games before the strongest player gets a turn. In the picture below, `k` is only 4 and the strongest player stands far back.

<figure data-figure="early-winner"></figure>

Player 1 is done after four games, and player 5 never plays. So after each game we also check whether the streak has reached `k`.

This run catches another slip too. If a new champion starts at 0, player 1 has only three wins when player 5 arrives. That code returns 5, but the answer is 1.

### Why it ends quickly

A loser goes behind everyone who has not played yet. So the challengers come in starting order: player 1, then player 2, and so on. The strongest player is at position `n - 1` at the latest, so they reach the front within `n - 1` games.

### Cost

Finding the strongest player is one pass, and then at most `n - 1` games are played. Each game is constant work, because a double-ended queue removes from the front and adds to the back in one step. The total is O(n) time, whatever `k` is, and O(n) space for the queue.

The space can go too. Before the strongest player arrives, no loser ever gets a second game. So we can walk the array once, keep only the champion and the streak, and never store the line. That is O(1) space.
