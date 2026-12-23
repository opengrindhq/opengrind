## Pattern

Greedy on sorted intervals. Sort by end, then decide each meeting once, comparing it with the last one taken.

## Key insight

When meetings clash, give the room to the one that ends first. Whatever fits after a later end also fits after an earlier end, so this choice never costs a later meeting.

## Questions that lead there

1. Show `question`. Which of these meetings can't share the room? What about 1 to 3 and 3 to 5?
2. How would you find the answer with no cleverness at all? How many groups is that for 30 meetings?
3. Show `free-time` at its first stage. Only one of these three can have the room. Which would you pick, and why?
4. Now show the free time each one leaves. Does it matter when the chosen meeting started, or how long it is?
5. Is there a later meeting that fits after 5 or 8 but not after 3? Show the last stage.
6. So in which order would you go through the meetings?
7. What do you need to remember about the ones you took? Show `walk`, then step through it.
8. The next meeting starts before the last taken end. Why must the two clash, even when it starts before the taken one does?
9. What if you went in order of start instead? Show `earliest-start`, then step through it.
10. What if you took the shortest meetings first? Show `shortest`, then step through it.

## Traps

- **Taking the earliest start.** Ask: "What if the first meeting runs all day?" Let them run `long-first-trap`.
- **Taking the shortest meeting.** Ask: "Can a short meeting sit across two others?" Let them run `short-middle-trap`.
- **Letting touching meetings share the room.** Ask what the statement says about a meeting that starts as another ends. Let them run `touch-chain`.
- **Moving the last end after skipping a meeting.** Ask which meeting is still in the room. Only a taken one closes the time. Let them run `touch-chain`.

## Prerequisites

- Sorting a list by a key, and keeping two lists in step while sorting.
- Telling whether two meetings overlap.
- Saying why a greedy step is safe, at least informally.
