## Pattern

Union-find: read the links in time order, merge groups, and stop when one group is left.

## Key insight

A friendship between two groups leaves one group fewer. A friendship inside one group changes nothing. So count the groups, and the log that brings the count to 1 gives the answer.

## Questions that lead there

1. Show `question`. At time 5, who is acquainted with whom?
2. How many separate groups are there before any friendship? How many when everyone is acquainted?
3. How would you check one moment in time, with no cleverness at all? Show `rebuild`, then step through it.
4. How many logs do those five rebuilds read in all? Which of those reads were needed?
5. Can a group ever split? So what could you keep from one log to the next?
6. What are the two things a new friendship can do to the number of groups?
7. How can you tell quickly that two people are in one group? Show `merge` at its start, and find the root of any person.
8. Step through `merge`. Before the log at 11, ask what the count will do.
9. Why can't any time before 14 be the answer?
10. What do you return if the logs run out and two groups are left?

## Traps

- **Counting friendships.** Ask: "Does a friendship between two people who are already linked help?" Let them run `redundant-friendship`.
- **Reading the logs as given.** Ask: "Are the logs in the order they happened?" Let them run `logs-out-of-order`.
- **Returning a time when someone is left out.** Ask: "What does your code return if one person never gets a friend?" Let them run `never-joined`.
- **Returning the last log's time.** Ask what the logs after the final merge do. Let them run `example-4`.
- **Joining the people and not their roots.** Ask: "If you change the parent of someone who isn't a root, who gets left behind?" Let them run `redundant-friendship`.

## Prerequisites

- Sorting a list of records by one field.
- What it means for two people to be linked through others.
- Union-find helps, but the lesson builds it from groups and parents.
