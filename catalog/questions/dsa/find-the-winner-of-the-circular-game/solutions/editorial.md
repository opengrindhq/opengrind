## Rotate a queue and remove

Friends keep leaving, so the circle has gaps. Every count has to step over them. A count can also go round the circle more than once.

A queue has no gaps. Put the friends in it in clockwise order, with the friend who starts the round at the front. Counting a friend who stays means moving them from the front to the back. Do that `k - 1` times. The friend now at the front is the last one counted, so remove them.

The new front is the next friend clockwise. That is exactly where the next round starts, so repeat until one friend is left.

The picture below plays the first example, seven friends counting three. In the last round, watch the count pass friend 1 twice.

<figure data-figure="rounds"></figure>

The usual slip is moving `k` friends instead of `k - 1`. The starting friend is already the first one counted. On `n = 7, k = 3` that slip returns 2, not 4.

Another slip is to keep the friends in fixed seats and count the empty ones too. On `n = 6, k = 4` it returns 3, not 5.

### Cost

There are `n - 1` rounds, and each moves `k - 1` friends. That is O(n × k) time. The queue holds the friends, so it is O(n) space. With `n` at most 500, this passes easily. But it tracks every friend, and we only want one.

## Track the winner's seat as the circle grows

After one friend leaves, the rest play the same game with one friend fewer. Only the starting friend is different.

So stop using names, and number the seats. Seat 0 is the friend the round starts at. The picture below plays the same rounds, with one row for each circle. Follow the green friend, who wins.

<figure data-figure="seats"></figure>

Each round uses up the first `k` seats: `k - 1` friends who stay and one who leaves. The next round starts right after them. So every friend who stays is `k` seats closer to the start, going round the circle.

Going up a row undoes that. The same friend sits `k` seats further on, wrapping at the end of the bigger circle:

`seat = (seat + k) mod size`

We don't know the winner's seat in the full circle. But in a circle of one, the winner is in seat 0. Start there and climb, one friend at a time.

The picture below does this. Blue marks the `k` seats moved. When they run past the end of the row, the seat wraps back to the front.

<figure data-figure="grow"></figure>

The green cells are the same as before, found without playing a round.

### Why it's correct

The game with `size` friends becomes the game with `size - 1` friends after one round. Both have the same winner. So if the seat is right in the smaller circle, moving it `k` seats on makes it right in the bigger one. It is right in a circle of one, so it is right all the way up.

Two details matter:

- **Wrap by the current size, not by `n`.** On `n = 7, k = 3`, wrapping by 7 every time returns 5, not 4.
- **Add 1 at the end.** Seats are numbered from 0 and friends from 1.

This way of building each answer from the one before is called a recurrence. The puzzle itself is known as the Josephus problem.

### Cost

One loop runs from 2 to `n`, with constant work each time. That is O(n) time. Only the seat is kept, so it is O(1) space.
