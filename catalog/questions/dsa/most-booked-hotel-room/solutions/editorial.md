## Count only the bookings

The bookings of one room are scattered through the log, with releases and other rooms mixed in.

We could pick one room, read the whole log and count its bookings, then start again for the next room. A digit and a letter make 10 × 26 = 260 possible rooms. With 100,000 events, that is up to 26 million reads. Most of them look at an event for some other room.

But every event names its own room. So one read of the log is enough, if we keep a count for every room as we go. A **hash map** does this: it finds a value by its key. Here the key is the room id, and the value is its count.

The picture below reads the first example. Watch what a release does to the boxes.

<figure data-figure="counting"></figure>

A booking adds 1 to its room's count. A release changes nothing, because its booking was counted when it happened. Two near-misses get this wrong.

**Adding 1 for a release too.** A room that was booked and released then looks busier than a room that is still booked. The picture below shows this on the test `freed-room-tie`.

<figure data-figure="count-releases"></figure>

**Taking 1 away for a release.** That counts who is still booked now, not how often a room was booked. On the first example, 5C and 0Z would both end on 1, and the code would return 0Z.

### Choosing the best room

Now go through the counts once and keep the best room so far. A room takes over when its count is higher.

<figure data-figure="highest"></figure>

When the counts are equal, the ids decide. The rooms are not in dictionary order, so a later room can still win a tie. The picture below shows a log where every room was booked once. Watch the second room take over.

<figure data-figure="ties"></figure>

Code that checks only for a higher count would keep 9Z here if it met 9Z first. The answer is 0A.

Every id is a digit and then a letter. Comparing two ids as strings compares the digits, then the letters, and that is dictionary order.

### Why it's correct

Each booking adds 1 to exactly one count, and nothing else changes a count. So at the end each count is the number of times that room was booked.

Every booked room is then compared with the best so far. A room that loses has a lower count, or the same count and a later id. The best only ever gets better, so a beaten room could never win later. The room left at the end beats all the others.

The first event of a valid log is always a booking, so at least one room has a count.

### Cost

We read each of the `n` events once, and each lookup takes constant time on average. Going through the counts takes at most 260 steps. So the time is O(n).

Reading the log again for each room is also O(n), since 260 is fixed. But one read does up to 260 times less work.

The map holds at most 260 counts, however long the log is. So the space is O(1).
