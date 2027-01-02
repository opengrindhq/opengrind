## Walk through the days

The walk keeps falling back to rooms you have already seen. So the last room can be very far away, even with few rooms.

The simplest way is to follow the rules. Keep a visit count for each room. Each day, add one to today's room, then let the new count choose tomorrow's room. Only an even count moves you up, and only by one room. So no room is skipped, and the first day in the last room is the answer.

The picture below walks the first example, one day at a time. Watch the row of days fill up, and look for a stretch that comes twice.

<figure data-figure="each-day"></figure>

This is correct, and it needs only O(n) space for the counts. But it takes one step per day, and the number of days can double with every room. With `next_visit` all zeros, 30 rooms already take over a billion days. We need to get past a room without walking every day.

## Add up the days room by room

Look at the repeated stretch again. Room 2 sent you back to room 1, and the trip from room 1 to room 2 came out the same as before.

That always happens. You can only leave a room upward on an even visit. So when you first reach room `i`, every room below it has an even count. The rules look only at odd or even, so an even count acts like no visits at all. Going back repeats an old trip exactly.

And we know how long the old trip was. Let `first_day[i]` be the first day in room `i`, and let `back = next_visit[i]`. The trip from `back` up to `i` took `first_day[i] - first_day[back]` days.

So getting past room `i` takes three parts: one day to go back, the repeated trip, and one day to step on. The step on is certain, because you are now in room `i` for the second time.

`first_day[i + 1] = first_day[i] + 1 + (first_day[i] - first_day[back]) + 1`

The picture below runs this on the same example. The blue stretch of days is the old trip, and the orange one marked "again" is its copy. Each step fills in one more first day.

<figure data-figure="room-by-room"></figure>

Keeping the first days is the same as keeping a running total, or prefix sum, of the days each room adds. Any trip between two rooms is then one subtraction. Building each answer from earlier answers is dynamic programming.

### Traps

The repeated trip passes through every room from `back` to `i`, not only `back`. Counting only `back` gives 10 on `next_visit = [0, 0, 0, 0]`, but the answer is 14.

The days are kept modulo `10^9 + 7`, so a later first day can hold a smaller number than an earlier one. The subtraction can then go below zero. In C++, Java and JavaScript, add the modulus before taking the remainder.

### Cost

There is one step for each room but the last, and each step does constant work. That is O(n) time. The list of first days takes O(n) space.
