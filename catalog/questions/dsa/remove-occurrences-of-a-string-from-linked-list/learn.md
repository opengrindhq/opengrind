## Pattern

One read from the end with a stack of kept letters: keep each letter, and remove a copy when the top letters spell the pattern.

## Key insight

The kept letters never hold a copy, so a new copy must start with the letter just read. The top of the stack is the only place to look. That holds for copies a removal makes too, because the next letter lands right on what the removal left.

## Questions that lead there

1. Show `question`. Which copy goes first when two overlap?
2. What if you just do what the question says? Show `round-by-round`, then step through it.
3. There was only one copy at the start. Where did the second one come from?
4. After a removal, which letters does the next search read again for nothing?
5. Now read the list only once, from the end, and keep the letters left so far. When a letter lands, where must a new copy start?
6. So how many letters do you compare after each one? What structure adds and removes at one end? Show `read-once`, then step through it.
7. When a copy is removed, what does the next letter land on?
8. Why is the first copy completed always the one furthest right? Show `overlap-from-end`, then step through it.
9. What changes if you read from the front? Show `overlap-from-front`, then step through it.
10. Could you scan the original list once and jump past each copy? Show `no-second-look`, then step through it.
11. The newest kept letter is the head of the answer. In which order do you build the new list?

## Traps

- **Reading from the front.** Ask: "Two copies overlap. Which one do you complete first?" Let them run `trap-left-to-right`.
- **Comparing only the original neighbours.** Ask: "Which letters stand side by side after a removal?" Let them run `trap-no-recheck`.
- **Stopping after the first removal.** Ask: "Could one removal make a copy, and that one another?" Let them run `deep-cascade`.
- **Comparing in the wrong direction.** Ask: "Does the newest kept letter go with the first or the last letter of the pattern?" Let them run `rising-letters`.
- **Returning the list in reverse.** Ask: "Which kept letter is the new head?" Let them run `falling-letters`.

## Prerequisites

- Walking a linked list, and building a new one by adding at the front.
- A list you can add to and take from at one end.
- Comparing a short run of letters with a pattern.
