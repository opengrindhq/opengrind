## Pattern

Frequency counting: count every item once, then read the items again and use the counts to answer.

## Key insight

You can't tell if a letter is unique when you first read it, because a copy may come later. After one full pass its count is final, and one look at the count settles any position.

## Questions that lead there

1. Show `question`. How would you check whether the first letter is somewhere else in the string?
2. Do that for every position, from the front. Show `count-again`, then step through it.
3. How many letters does each step read? How many reads could that be for 100,000 letters?
4. Two of the positions tried hold the same letter. Did the second count tell us anything new?
5. So what would you like to know about every letter before you choose a position?
6. Can one pass collect that for all the letters? How many counts do you need?
7. Show `count-then-look` and step through the first pass. Why can't we answer as soon as a count is 1?
8. All the counts are final. Two letters have a count of 1. How do you find the one that comes first? Step through the second pass.
9. What happens when no letter has a count of 1? Show `none-left`, then step through it.

## Traps

- **Checking only the neighbours.** Ask what happens when the other copy of a letter is far away. Let them run `neighbour-trap`.
- **Returning the last unique position.** Ask what the scan should do the moment it finds a count of 1. Let them run `last-unique-trap`.
- **Choosing during the first pass.** Ask whether a count of 1 can still change. Let them run `two-singles`.
- **Scanning the counts instead of the string.** Ask what order the counts are in, and what order the question cares about. Let them run `keyboard-row`.

## Prerequisites

- Reading a string by position.
- A list used as a table of counts, with one slot for each letter.
