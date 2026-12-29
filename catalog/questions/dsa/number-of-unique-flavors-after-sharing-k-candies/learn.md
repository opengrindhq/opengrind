## Pattern

A sliding window of fixed size, where the window is the part we give away and the counts describe the part we keep. Update the counts from the two candies that change sides, and never read the whole row again.

## Key insight

A flavor is lost only when the last kept candy of that flavor goes. Moving the block one place changes two candies, so two counts are all we need to look at.

## Questions that lead there

1. Show `question`. If you give away a candy, do you always lose its flavor?
2. How would you find the best block with no cleverness at all? Show `rebuild`, then step through it.
3. What do the orange cells say about the work? How much is that for 100,000 candies and a small k?
4. Could you count all the flavors once, then subtract the flavors in the block? Show `shortcut`, then step through it.
5. So what do you need to know about a flavor before you can say it is lost?
6. Move the block one place. Which candies change sides?
7. When the candy behind the block comes back, when do you gain a flavor?
8. When the next candy goes, when do you lose one? Show `slide`, then step through it.
9. In one step of that picture a flavor is gained and another is lost. What happens to the number of flavors?
10. What happens when k is 0, or when every candy is given away?

## Traps

- **Subtracting the flavors in the block.** A flavor in the block may also be outside it. Show the picture of the shortcut, then let them run `shared-flavor-trap`.
- **Keeping a set in place of counts.** One candy leaving wipes out the flavor, even with others still kept. Let them run `all-equal-kept`.
- **Using the size of the map.** A flavor whose count is 0 is still in the map. Ask how many flavors are kept when the only candy goes. Let them run `single-candy-given`.
- **Forgetting the candy that comes back.** Then the kept candies only ever shrink. Let them run `best-inside-block`.
- **Starting the best at 0 and skipping the first block.** The first block can be the best one. Let them run `zero-flavor`.

## Prerequisites

- Arrays, and a single pass over them.
- Counting with a hash map.
- What a set does with repeated values.
