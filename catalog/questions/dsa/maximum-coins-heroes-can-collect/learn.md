## Pattern

Sort the monsters once and add up their coins once. Then use binary search on the sorted powers for each hero.

## Key insight

From weakest to strongest, the monsters a hero beats are always one front part. The coins of each front part, its running total, are the same for every hero, so work them all out once. Each hero then only has to find where its front part ends.

## Questions that lead there

1. Show `question`. Which monsters does hero 5 beat, and how many coins is that?
2. How would you answer one hero with no trick at all? Show `every-monster`, then step through it.
3. A monster is too strong. Can you stop there? What would have to be true of the list?
4. How many looks do 100,000 heroes against 100,000 monsters take?
5. Suppose the monsters stood from weakest to strongest. Where would the ones a hero beats be? Show `front-part`, then step through it.
6. When you move a monster, what has to move with it?
7. Do the coins of the 3 weakest monsters depend on the hero?
8. How do you get the coins of the first 4 monsters from those of the first 3? Show `front-totals`, then step through it.
9. Now you have those boxes. What does a hero still need to find?
10. The hero beats the middle monster. What do you know about the ones before it? And if it is too strong, what about the ones after it?
11. Show `search`, then step through it. For hero 1, where do lo and hi meet, and what is in that box?

## Traps

- **Leaving out equal power.** Ask whether a hero beats a monster of exactly its own power. Let them run `equal-power`.
- **Sorting the powers without the coins.** Ask which coins belong to the weakest monster now. Let them run `example-1`: hero 5 returns 10 instead of 12.
- **Sorting the heroes.** Ask which hero each answer belongs to after that. Let them run `example-1`.
- **Stopping the scan early.** Ask what happens when a strong monster comes before a weak one. Let them run `unsorted-input`: hero 5 returns 0 instead of 2.
- **Starting hi at the last index.** Ask which box would answer a hero that beats every monster. Let them run `example-1`: hero 10 returns 12 instead of 18.

## Prerequisites

- Sorting a list by one value while keeping a second value with it.
- Adding values up one by one.
- Halving a sorted list to find a place in it.
