## Pattern

Build the target from left to right, and only make moves that leave the finished part alone.

## Key insight

The letter position `i` needs is always at `i` or to its right. Take the first one there. Swapping it left changes nothing before `i`. So once a position matches, it stays fixed, and after the last position `s` is the target.

## Questions that lead there

1. Show `question`. What can one swap change, and what can it never change?
2. So which pairs of strings are impossible? How would you check that before any swap?
3. How could you find a path with no cleverness at all? How many different strings might that build for ten different letters?
4. Look only at position 0 of the target. Which letter must be there at the end, and where is it now?
5. Show `walk`, then step through it. Which positions does the second swap change?
6. Why does no later swap touch a green box?
7. What if the letter is three places away? Show `travel`, then step through it. What happens to the letters it passes?
8. Why does the list need the strings in between?
9. What if the target needs the same letter twice? Show `repeats`, then step through it. Where does the second search begin?
10. What if every search began at position 0? Show `from-start`, then step through it. Which b does it find the second time?
11. How many swaps can 50 letters need at most? Which part of the work costs the most?

## Traps

- **Searching from position 0 every time.** Ask: "Could the letter you found be fixed already?" Let them run `search-from-start-trap`.
- **Checking only which letters appear, not how many of each.** Ask: "How many a's does each string have?" Let them run `no-answer-counts`.
- **Swapping the two far letters in one go.** Ask: "Do those two sit side by side?" Let them run `reverse-three`.
- **Adding a string only when a position is finished.** Ask: "How many swaps are there between these two strings?" Let them run `repeats-to-front`.
- **Leaving out the starting string.** Ask: "What do you return when the strings already match?" Let them run `example-3`.

## Prerequisites

- Reading and swapping letters of a string by position.
- Comparing two strings' letters by sorting them.
