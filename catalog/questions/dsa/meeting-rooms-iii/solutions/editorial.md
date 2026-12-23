## Sweep meetings by start time

The rules are simple until every room is busy. Then meetings wait, their times move, and a moved meeting can hold up the ones after it.

The direct way is to play it out on a clock. At every hour, free the rooms that are done, then hand rooms to the meetings in line. That needs a list of waiting meetings, and it spends time on hours when nothing happens.

We don't need the clock or the list. Rooms go to meetings in the order they asked. So sort the meetings by the start they asked for, and place them one at a time. When a meeting's turn comes, everyone ahead of it already has a room and a finish time. If all rooms are busy, it is the next in line, and the first room to finish is its room.

### Placing one meeting

1. Free every room whose meeting has ended by this start.
2. If a room is free, take the lowest number and begin on time.
3. If not, take the room that finishes first and begin when it does.
4. Either way, the new finish time is the time it begins plus its length.

The picture below runs this on the fourth example, already sorted by start. Each row of the timetable is a room. Watch the last two meetings: both ask for a time when every room is in use.

<figure data-figure="timetable"></figure>

The meeting that asked for 6 shows why the order matters. Room 1 is given up at exactly 6, but the meeting that asked for 5 is ahead of it in line. Sorting by start settles that with no extra work.

### Finding the rooms quickly

We ask two questions again and again: which free room has the lowest number, and which busy room finishes first? A plain list of finish times answers both, but we would look at all `n` rooms for every meeting.

A min-heap keeps its smallest item on top and adds or removes one in O(log n). So keep two: the free rooms by number, and the busy rooms by finish time. Busy rooms that finish together are ordered by room number, so the lower one still goes first.

### Two ways to get it wrong

**Keeping the old end.** A meeting that waited ends later than it asked to. The picture below keeps the old end time instead, on `n = 2` and `[[4, 8], [9, 13], [5, 11], [8, 14], [11, 13]]`.

<figure data-figure="old-end"></figure>

Room 1 looks free while its meeting is still running, so it is given a meeting that belongs in room 0.

**Taking the room that was freed first.** A queue of free rooms feels natural, but the rule asks for the lowest number. The picture below uses a queue, on `n = 3` and `[[5, 7], [2, 7], [11, 13], [3, 5], [9, 13], [7, 13]]`.

<figure data-figure="freed-first"></figure>

One more trap comes at the end. Go through the counts from room 0 up, and change the answer only for a strictly larger count. Then a tie keeps the lower number.

### Cost

With `m` meetings, sorting takes O(m log m) time. Each meeting enters the busy heap once and leaves it at most once, and the free heap is the same, so the heaps take O(m log n). Setting up the rooms and reading the counts adds O(n). The sorted copy of the meetings takes O(m) space, and the heaps and counts take O(n).
