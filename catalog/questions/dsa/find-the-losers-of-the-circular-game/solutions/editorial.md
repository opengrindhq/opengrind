## Walk every place

The rules are simple, but each throw is longer than the last. Soon the ball flies past the last friend, and perhaps round the whole circle.

The plainest way is to play the game as told. Move the ball one friend at a time, and go back to friend 1 after friend `n`. When the throw ends, look for that friend in a list of everyone who has caught the ball. If they are there, stop. If not, add them and throw again.

The picture below plays the second example, with seven friends and `k = 2`. Each step is one round. Watch the rows of the grid grow: every blue cell is one move.

<figure data-figure="walk-places"></figure>

This is correct. Each round before the last adds a new friend, so there are at most `n` rounds. But round `r` takes `r * k` moves, so all the rounds together can take about `k * n² / 2`. That is O(n² × k) time. The list of catchers takes O(n) space.

In the last round above, eight moves had the same effect as one. Seven of them only went round the circle.

## Follow the ball

A whole lap brings the ball back to where it was. So only the part of a throw left after whole laps matters, and the remainder gives us that in one sum.

Count positions from 0, so friend 1 is at position 0 and friend `n` is at position `n - 1`. Then the next position is `(pos + turn * k) % n`. The remainder after dividing by `n` is always from 0 to `n - 1`, so it is always a real position.

We also don't need to search a list. Keep one yes-or-no mark for each position, in an array called `received`. Checking whether a friend has caught the ball is then one look.

The picture below plays the same game this way. Find the number where each throw ends in the grid. Its column is the friend who catches the ball.

<figure data-figure="jump"></figure>

Playing out the rules step by step like this is called simulation. The marks are a visited set.

### Why it stops at the right time

Mark friend 1 before the first throw, since holding the ball at the start counts. After each throw, check the mark first and set it second. An unmarked friend has caught the ball for the first time. A marked friend has just caught it again, so the game is over.

It is tempting to play `n` rounds and skip the check. The picture below does that with ten friends and `k = 1`. The real game ends in round 4, back at friend 1.

<figure data-figure="no-stop"></figure>

Friends 6 and 9 catch the ball only in rounds that should never be played. So this version leaves them out of the answer.

### Why positions start at 0

With friend numbers, `(friend + turn * k) % n` gives 0 when the ball reaches friend `n`, and there is no friend 0. In the second example, round 2 goes from friend 3 to friend 7, and 7 mod 7 is 0. Count from 0 inside the loop, and add 1 only when writing the answer.

### Cost

Each round marks a new friend or ends the game, so there are at most `n` rounds. Each takes constant work. One last pass collects the unmarked friends in order, so the time is O(n). The marks take O(n) space.
