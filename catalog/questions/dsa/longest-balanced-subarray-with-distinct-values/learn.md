## Pattern

Running counts from the front of the list, a hash map from their differences to the starts that had them, and a lowest allowed start that only moves forward.

## Key insight

Two positions with the same gaps between the three counts have a balanced run between them. A repeated value rules out every start up to its earlier copy for good, so the earliest start left with the same gaps gives the longest run.

## Questions that lead there

1. Show `question`. What two things must be true of a run?
2. How would you find the longest one with no cleverness? When can a scan from one start give up? Show `every-window`, then step through it.
3. How many runs is that for 100,000 pairs when no value repeats?
4. Forget the values. If you know the three counts before two positions, how can you tell that the run between them is balanced?
5. Do you need all three counts, or only how far apart they are? Show `same-gaps`, then step through it.
6. Several earlier starts have the same gaps. Which one do you want?
7. Now a value repeats. Which starts are ruled out, and could any of them be allowed again later?
8. In a list of starts kept in order, where are the ruled-out ones? Show `earliest-start`, then step through it.
9. How many times can one start be added and dropped?

## Traps

- **Ignoring the repeats.** Equal gaps say nothing about values. Let them run `repeat-trap`.
- **Moving the lowest start back.** The repeated value's earlier copy may already be ruled out. Ask: "Which starts did the first repeat rule out?" Let them run `old-repeat`.
- **Keeping only the first start for each pair of gaps.** That start may be ruled out while a later one is still good. Let them run `later-start`.
- **Keeping only the latest start.** It gives a shorter run than an earlier one that is still allowed. Let them run `example-1`.
- **Comparing only two categories.** One gap leaves the third category out. Let them run `two-pairs`.
- **Leaving out start 0.** Runs from the front of the list are then missed. Let them run `one-of-each`.

## Prerequisites

- Hash maps, and a queue that drops from the front.
- Running counts over a list.
- Finding the longest run without a repeat.
