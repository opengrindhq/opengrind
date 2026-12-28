## Look at everyone, every second

Who crosses next is not just whoever came first. It depends on what the door did one second ago.

So keep two facts about the door: the way it was last used, and the second that happened. If it was used in the second just before, the door favours that same way. If not, it favours out.

The simplest plan follows a clock. In each second, go through all the people and find who is waiting. Pick the lowest number going the favoured way. If there is none, pick the lowest number waiting.

The picture below runs this on the fourth example. Each row is a person and each column is a second. Watch person 1. They are ready at second 1, but persons 2 and 3 go in first, at seconds 1 and 2.

<figure data-figure="every-second"></figure>

In second 5 nobody crosses. That empty second matters: the door goes back to favouring out, so person 6 goes ahead of person 5.

The answers are right, but the work is wasteful. We look at all `n` people in every second, up to `T`, the last crossing. That is O(n · T) time and O(n) space. An arrival can be at second 1,000,000,000, so walking through every second is already too slow with two people.

## Keep a line for each direction

Look at two people going the same way. The one with the lower number is never ready later, because `arrival` is sorted. The rule also puts them first. So people going the same way always cross in number order.

This means we never need to search. Keep two lines, one for people going in and one for people going out. Each person joins the end of their own line when they are ready. The next to cross is always the front of one of the two lines. This kind of line, where you join at the back and leave from the front, is a queue.

One crossing now takes four small steps:

1. If both lines are empty, jump the clock to the next arrival.
2. Let everyone who is ready by now join their line.
3. Work out which way the door favours.
4. Send the front of that line. If it is empty, send the front of the other.

The picture below runs the same example. Compare the way the door favours with the line that moves.

<figure data-figure="two-lines"></figure>

It reaches the same timetable in seven steps, one for each person. The empty second 5 took no step at all, because the clock jumped from 5 to 6.

### Why it's correct

Whenever somebody crosses, the two lines hold exactly the people waiting. The front of each line is the lowest number going that way. The rule only ever picks one of those two people, so nobody else needs checking. The clock jumps only when nobody is waiting, so it skips only seconds when the door is unused.

### The trap: the direction runs out

It is tempting to store the last direction and forget when it was used. The picture below does that with three people. Person 0 goes in, and then the door is unused for four seconds.

<figure data-figure="old-direction"></figure>

That version still favours in at second 5, so it returns `[0, 6, 5]`. The right answer is `[0, 5, 6]`. A jump of the clock must not hide the gap. That is why the code stores the second of the last crossing and compares it with `t - 1`.

The start needs the same care. The door is unused before second 0, so out must be favoured first. The code starts its memory at direction out and second -2, which says "not used just before". Starting it at in and second -1 would favour in, and the first example would come out wrong.

### Cost

Each pass sends one person through, so there are `n` passes. Each person joins a line once and leaves it once. That is O(n) time, however long the gaps are. The lines and the answer take O(n) space.
