## Pattern

Binary search over sorted times, with a breadth-first search from every user as the test.

## Key insight

A new connection never makes a path longer, so once the network is good it stays good. One measurement in the middle rules out a whole side.

## Questions that lead there

1. Show `question`. What two things make a network good?
2. At which moments can the answer change? Do we need to look between two connection times?
3. Here is one network. How would you find who is farthest from user 0?
4. Is one start enough to call a network good? Is one start enough to call it not good?
5. What should the measurement say when a user can't be reached at all?
6. How would you find the first good time with no cleverness? Show `each-moment`, then step through it.
7. At the second time everyone is joined. Why isn't that the answer?
8. Add a connection to a good network. Can any path get longer?
9. So what do you know about the times after a good one, and before one that isn't? Show `halve-moments`, then step through it.
10. Why does the middle time stay when it is good, and go when it isn't?

## Traps

- **Stopping once everyone is joined.** Ask: "How far apart are the two ends?" Let them run `example-1`.
- **Missing users nobody reached.** Ask: "What does your check say about two users with no path?" Let them run `two-islands`.
- **Wanting less than the limit.** Ask whether a path of exactly k connections is allowed. Let them run `path-diameter-trap`.
- **Trusting the order given.** Ask whether the list is in order of time. Let them run `unsorted-input`.
- **Returning the position.** The answer is the time of that connection, not its place in the sorted list. Let them run `example-1`.

## Prerequisites

- Breadth-first search for shortest distances in a graph where every line counts as one.
- Binary search for the first place where a check turns true.
