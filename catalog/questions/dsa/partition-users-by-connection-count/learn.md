## Pattern

Replay a log on a set of live links, then count from the final set with a hash map.

## Key insight

Whether an event changes a count depends on whether the pair is linked right now. So keep the live links themselves, and count them once after the last event.

## Questions that lead there

1. Show `question`. Which of these events change nothing?
2. Suppose you keep only one number for each user. What would you do at a connect, and at a disconnect? Show `event-counts`, then step through it.
3. Which user ends up in the wrong list, and which event caused it?
4. What would you need to know, before changing a count, to get that event right?
5. So what could you keep instead of the counts while reading the log?
6. One event says ben, ana and an earlier one says ana, ben. How do you make sure they are the same link?
7. What should happen when a link is added twice, or removed when it isn't there? Show `replay`, then step through it.
8. Eve is in one event only, and it changes nothing. Should eve be in the answer? Where do you note the name?
9. The log is over. How do you get each user's count from the live links? Show `tally`, then step through it.
10. A user has exactly n links. Which list is that? Show `split`, then step through it.
11. How many steps does all this take for 100,000 events?

## Traps

- **Adding and subtracting for every event.** Ask: "What if the pair is linked already?" Let them run `example-2`.
- **Treating the two orders of a pair as two links.** Ask: "Does this disconnect find the link that the connect made?" Let them run `example-2`.
- **Leaving out users with no links.** Counting only from the final links never meets them. Let them run `disconnect-first`.
- **Putting a user with exactly n links in the first list.** Ask what "n or more" says about n itself. Let them run `exact-threshold`.
- **Removing a link without asking whether it is there.** In some languages that stops the program with an error. Let them run `example-3`.

## Prerequisites

- Looping over a list of rows.
- Adding to a set and removing from it.
- Storing and changing a value under a key in a hash map.
