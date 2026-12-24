## Pattern

A difference array: note where each match starts and ends, then add the changes up to see which characters are covered.

## Key insight

Settle which characters are covered before writing any tag. Matches that overlap or touch then form one covered part, with one opening tag and one closing tag.

## Questions that lead there

1. Show `question`. Which characters should end up bold, and why?
2. Wrap each match in its own tags. What goes wrong at the `b`?
3. What would you want to know about each character before you write any tag?
4. A match covers several characters in a row. Where along `s` does anything change because of it?
5. Show `record`, then step through it. What does a match write, and what does a miss write?
6. Why is there one box more than `s` has characters?
7. Show `total`, then step through it. What does a count of 2 mean? What does 0 mean?
8. How can you tell that a covered part starts at this character? How can you tell that it ends? Show `tags`, then step through it.
9. What if two matches only touch? Show `kept-apart`, then step through it. Why does it write two pairs of tags?
10. Show `touching`, then step to position 2. Why doesn't the count drop to 0?

## Traps

- **Stopping at the first match.** Ask: "How many times can one word appear?" Let them run `second-match`.
- **Joining only matches that overlap.** Ask: "One match ends right where the next starts. Is there a plain character between them?" Let them run `adjacent-merge`.
- **Taking 1 away on the last character of a match.** Ask: "Is that character still covered?" Let them run `single-char`.
- **A word longer than the string.** Ask: "At how many positions does it fit?" Let them run `word-longer-than-s`.

## Prerequisites

- Comparing a word with a string at a given position.
- Keeping a count while reading a list from left to right.
