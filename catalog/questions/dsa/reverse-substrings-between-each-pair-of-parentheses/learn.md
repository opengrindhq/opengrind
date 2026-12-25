## Pattern

Matching brackets with a stack, when each pair changes the order of what is inside it.

## Key insight

Reading a pair from right to left gives its letters reversed. So match the brackets first, then walk: at each bracket, cross to its partner and turn around.

## Questions that lead there

1. Show `question`. One pair sits inside the other. Which one can you reverse first, and why not the outer one?
2. Read the string from the left. What do you know about the pair that the first closing bracket ends?
3. Where do the letters of the outer pair wait while the inner pair is read? Show `close-and-turn`, then step through it.
4. In that run, what happened to `cd` in the end? How many times was it turned?
5. How many times is a letter moved if 1,000 pairs are around it?
6. Can you read a stretch of letters in reverse without moving any of them?
7. To walk a pair backwards, where must you start? What do you need to know at the opening bracket? Show `find-partners`, then step through it.
8. You walk left inside the outer pair and meet the inner one. Which way should you walk inside it? Show `walk`, then step through it.
9. When you have walked the whole inside of a pair, which bracket do you stand on? How do you get out?

## Traps

- **Reversing only the outermost pairs.** Ask how many times the inner letters should turn. Let them run `outer-first-trap`.
- **Jumping without turning around.** The walk leaves the pair at once and copies none of its letters. Let them run `plain-pair`.
- **Matching a closing bracket with the first one still open.** Ask which bracket opened last. Let them run `outer-first-trap`.
- **Replacing the list below instead of adding to it.** The letters before the inner pair are lost. Let them run `mixed-depth`.

## Prerequisites

- A stack: adding and taking only at the top.
- Reading a string by position, in either direction.
