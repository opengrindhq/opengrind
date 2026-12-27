## Pattern

Binary search on a sorted array with gaps: when the middle is empty, the nearest word before it decides.

## Key insight

An empty string says nothing about order, but the nearest word before it does. The cells between that word and the middle are all empty. So one comparison still rules out the middle and a whole side.

## Questions that lead there

1. Show `question`. How would you find the target with no cleverness at all? Step through `scan`. How much does one step rule out?
2. If there were no empty strings, what would you do with sorted words?
3. Now the middle is empty. What happens if you compare it with the target anyway? Show `trusts-empty`, then step through it. Which step is the mistake?
4. What does an empty cell tell you about the words on each side of it?
5. Show `one-word`, the first stage only. Which cell nearby could you compare instead?
6. Say that word comes before the target. What can go? What about the empty cells you stepped over?
7. And if that word comes after the target? Show the rest of `one-word`.
8. What do you do after that? Show `step-back`, then step through it.
9. What if you step back and meet no word at all? Which side can you rule out? Step through `no-word`.
10. How do you know the target isn't there? Step through `missing`. In the third round, why does the step back stop at once?
11. How many rounds can 10,000 entries take? When is one round slow?

## Traps

- **Comparing an empty middle.** Ask: "The middle is empty. Is the target before it or after it?" Let them run `trap-empty-mid`.
- **Going left when no word is found.** Ask: "Everything from lo to the middle is empty. Where can the target still be?" Let them run `example-3`.
- **Stepping back with no limit.** Ask: "The first cells are all empty. Where does the walk back stop?" Let them run `only-empty`.
- **Stopping while one cell is left.** Ask: "Lo and hi have met. Has anyone looked at that cell?" Let them run `single-hit`.
- **Counting only the words.** Ask: "Does an empty string take up a position?" Let them run `example-1`.
- **Claiming it is always logarithmic.** Ask how many cells one step back can cross in `mostly-empty`.

## Prerequisites

- Binary search on a sorted array, including the loop bounds.
- Comparing two strings in alphabetical order.
