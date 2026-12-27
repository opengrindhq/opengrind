## Pattern

Binary search on the answer: test one limit with a greedy walk, and rule out every limit on one side of it.

## Key insight

For one limit, the server first in line runs out of reach first, so it is always safe to serve it first. And moves that fit one limit fit every longer one, so one test settles a whole side.

## Questions that lead there

1. Show `question`. Which servers have extra load, and which have spare room? How far does each extra unit have to go?
2. Suppose I name a limit, such as 2. What would you need to check?
3. Walk from the left. An overloaded server finds no spare room behind it. What does its load do?
4. Two servers are waiting and a server offers room. Which one goes first, and why? Show `sweep`, then step through it. Stop when server 2 offers its room.
5. What tells you that a limit has failed, before the walk is over?
6. Can load move to the left? Which line makes that happen?
7. How many limits might you have to test, and what does that cost for 100,000 servers?
8. Limit 3 works. What do you know about limit 4? Limit 1 fails. What do you know about limit 0?
9. So which limit should you test first? Show `halve`, then step through it.
10. When `mid` works, why does `hi` move onto `mid` and not below it?
11. What would the search return if no limit worked at all?

## Traps

- **Moving load only to the right.** Ask: "What if the only spare room is on the left?" Let them run `leftward-trap`.
- **Serving the last in line first.** Ask: "Which waiting server still has a later chance?" Let them run `example-4`, where that order returns 3.
- **Keeping spare room that is out of reach.** Ask: "The room is still there. Is it close enough?" Let them run `spare-both-sides`, where that version returns 0.
- **Not testing the longest limit.** Ask: "What does the search end on when there is too little room?" Let them run `all-equal-short`, where that version returns 4.
- **Giving up one server too early.** Ask: "Is a move of exactly the limit allowed?" Let them run `example-2`, where that version returns -1.

## Prerequisites

- A queue, a line where the first in is the first out.
- Binary search on a sorted list.
