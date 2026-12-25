## Pattern

Do the reading once, when the object is made. Group the words by a key worked out from each one, then answer a call from the one group with its key.

## Key insight

A word can only clash with words that share its abbreviation. So keep the different words of each abbreviation together, and a call reads one group: true if it is missing, or holds only the asked word.

## Questions that lead there

1. Show `question`. What are the abbreviations of deer and door? Why is the answer for dear false?
2. What two things must hold for a dictionary word to clash with the asked word?
3. How would you answer just one call? Show `scan`, then step through it. What should happen when the scan meets deer itself?
4. How many words is that for 5,000 calls on 30,000 words? Which part of the work is the same every time?
5. Which dictionary words could possibly make a call false? So what could you put together once?
6. Show `build`, then step through it. Before the second card, ask what should change.
7. Show `ask` at its start. Before each step, ask which group the call reads, and what it will answer.
8. The calls for card and cord read the same group. Why do they get different answers?
9. What does one call cost now, and does the size of the dictionary matter?

## Traps

- **False because the abbreviation exists.** Ask: "The only word there is the one you asked about. What does it clash with?" Let them run `exact-match-only`.
- **True because the group holds one word.** Ask: "The group holds dig, and you asked about dog. Is that a clash?" Let them run `shared-abbr`.
- **True because the asked word is in the group.** Ask: "Who else is in there?" Let them run `repeated-plus-other`.
- **Counting copies as different words.** Ask: "The dictionary lists dog three times. How many different words is that?" Let them run `repeated-entry`.

## Prerequisites

- Hash maps and sets.
- Writing a small function that turns a string into a key.
