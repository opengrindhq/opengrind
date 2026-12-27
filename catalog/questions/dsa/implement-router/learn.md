## Pattern

One store for each kind of question: a queue for order, a set for duplicates, and a sorted list of times for each destination, counted with binary search.

## Key insight

Packets leave in the order they came. So the packet leaving always has the earliest time still counted for its destination. Moving one number past it keeps that list right, with no search and no deleting from the middle.

## Questions that lead there

1. Show `question`. The router has room for two packets. What does the second add return, and which packet goes when the third one is stored?
2. Keep all packets in one list, oldest first. Which calls are quick, and which must read the whole list?
3. How many reads is that for 50,000 stored packets and 50,000 counts?
4. What would tell you at once whether this exact packet is stored?
5. To count for one destination, whose times do you need? Nobody sorts them, so why are they in order?
6. A packet leaves. Where in its destination's list is its time? Show `three-places`, then step through it up to the first cross.
7. So what is the least you must remember to keep that list right?
8. The times to count sit side by side. Which two positions give you how many there are? Show `two-cuts`, then step through it.
9. What happens if a packet leaves the queue but stays in the set? Show `never-cleared`, then step through it.

## Traps

- **Leaving a gone packet in the set.** Ask whether a forwarded packet is still a duplicate. Let them run `re-add-after-eviction` and `re-add-after-forward`.
- **Making room before the duplicate check.** Ask what a refused packet should cost. Let them run `example-4`: the first count comes out one too low.
- **Counting packets that have left.** Ask which times in the list still belong to a stored packet. Let them run `eviction-changes-count`.
- **Leaving out the end of the range.** Both ends count. Let them run `example-3`, where a packet's time is exactly the end time.
- **Comparing only some of the values.** Two packets can share a source and a time but go to different destinations. Let them run `same-time-other-destination`.

## Prerequisites

- Queues, hash sets and hash maps.
- Binary search for the first value at or past a bound in a sorted list.
