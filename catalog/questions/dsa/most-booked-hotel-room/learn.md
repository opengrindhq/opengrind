## Pattern

Counting with a hash map in one pass over a log, then one pass over the counts with a rule for ties.

## Key insight

Every event names its own room, so one read of the log can count for all rooms at once. Only a booking adds 1. A release ends a booking that was already counted. Then the highest count wins, and the id that comes first wins a tie.

## Questions that lead there

1. Show `question`. How many times was 5C booked? Which events did you look at, and which did you pass over?
2. How would you do that for every room? How many times would you read the log?
3. One event names one room. What could you keep for each room, so that one read is enough?
4. Show `counting`, then step through it. What does the first release change, and why?
5. What if a release added 1 as well? Show `count-releases`, then step through it. Which room looks too busy?
6. The log is finished. How do you find the best room from the counts? Show `highest`, then step through it.
7. 0Z comes before 5C in dictionary order. Why doesn't it win there?
8. Now every room has the same count. Show `ties`, then step through it. Why can't we keep the first room?
9. How much space do the counts take when the log gets ten times longer?

## Traps

- **Counting releases too.** Ask what a release should add to its room's count. Let them run `freed-room-tie`.
- **Taking 1 away for a release.** This finds the rooms still booked at the end. Ask whether releasing a room undoes its booking. Let them run `example-1`.
- **Keeping the first room on a tie.** Checking only for a higher count ignores the ids. Ask which room the statement wants when two rooms tie. Let them run `lex-tie-far-apart`.

## Prerequisites

- Going through a list of strings.
- Splitting a string into its first character and the rest.
- Looking up and changing a value in a hash map.
