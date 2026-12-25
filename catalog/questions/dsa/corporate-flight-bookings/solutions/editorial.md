## Fill each booking flight by flight

One booking is easy to apply. The trouble is that a booking can cover the whole row, and there can be thousands of bookings.

Start with the direct way. Take the bookings one by one, and add `seats` to every flight from `first` to `last`.

The picture below runs this on the fourth example, `bookings = [[2, 5, 20], [1, 3, 10], [4, 6, 5]]` with 6 flights. Each blue cell is one write. Watch how a longer booking needs more of them.

<figure data-figure="fill-each-flight"></figure>

It does exactly what the question says, so it is correct. But 20,000 bookings that each cover 20,000 flights need 400 million writes. That is O(n × m) time, for `n` flights and `m` bookings. The list we return is all it keeps, so it takes O(n) space.

## Record where each booking starts and stops

A booking adds the same seats to every flight it covers. So, reading from left to right, its seats appear once and disappear once. Everything between is a repeat.

So don't write the seats on each flight yet. Write only the changes. Keep a list `diff`, where each box says how a flight's seats differ from those of the flight before it. For each booking, add `seats` at `first`. Take them away at `last + 1`, the first flight it doesn't cover.

The picture below does this for the same three bookings. Watch the third one: it starts at flight 4, where the seats of another booking have just come off.

<figure data-figure="two-changes"></figure>

Box 4 needs both changes: −10 and +5 make −5. That is why we add to a box and never overwrite it.

Now turn the changes back into seats. Walk along the flights with a running total that starts at 0, and add one box at each flight. The total is the number of seats on that flight.

<figure data-figure="add-up"></figure>

The totals are 10, 30, 30, 25, 25, 5, the same as before. A list of changes like `diff` is called a difference array. The running total over it is a prefix sum: the sum of every box up to and including this one.

### Why the total is right

Take one booking and one flight. Before `first`, the booking has added nothing to the total. From `first` to `last`, it has added `seats`. After `last`, it has added `seats` and taken them away, which makes 0. So the total at a flight counts exactly the bookings that cover it.

The order of the bookings doesn't matter, because each box is only a sum.

### Where the seats come off

Flight `last` is still covered, so the seats must come off one flight later. Taking them off at `last` fails on `bookings = [[1, 2, 10], [2, 3, 20]]`: flight 2 shows 20, but it should show 30.

A booking can also end at flight `n`, and then `last + 1` is past the row. The picture below leaves out that box and uses box `n` instead. Two bookings of 3 and 2 seats cover all four flights. Watch flight 4.

<figure data-figure="no-spare-box"></figure>

So `diff` has a spare box after flight `n`. We write to it, but never read it.

### Cost

Each booking makes two writes, however long it is. The walk then reads one box for each flight. That is O(n + m) time. The code numbers its boxes from 0 to `n + 1`, so that box 1 is flight 1. Those `n + 2` boxes take O(n) space.
