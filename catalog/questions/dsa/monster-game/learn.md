## Pattern

Level by level counting. Group the things that behave the same, keep one count for each group, and build each level's counts from the level before.

## Key insight

A monster's power decides everything it makes. So monsters of the same power can be handled together, and how many there are is all we need to know.

## Questions that lead there

1. Show `question`. How many monsters does a monster of power 2 make when the modulus is 10? What are their powers?
2. What does a monster of power 3 make with the same modulus?
3. How would you play the levels with no cleverness at all? What would you write down for each level?
4. Show `every-monster`, then step through it. Which monsters does the purple one add? When does the total grow?
5. With modulus 50 and ten levels, the last level has almost 40 billion monsters. What happens to that list?
6. Look at the last list in `every-monster` again. How many monsters have power 0? What will each of them make?
7. So what is the least you need to know about a level to build the next one?
8. Show `counts`, then step through it. Why does every green box go up by the number in the purple box?
9. In `counts`, what does the total grow by when a power is handled?
10. Why is it safe to keep only the remainder of each count?
11. How much work is one level, and how much are all of them?

## Traps

- **Leaving the modulus off the number made.** Ask: "With modulus 4, how many monsters does the first one make?" It is 1, not 5. Let them run `zero-after-two`.
- **Writing the new counts into the old list.** Ask: "Is the monster of power 2 still there in level 2 because it was in level 1?" Let them run `three-levels-big`.
- **Returning only the last level.** Ask: "Which levels does the question want counted?" Let them run `two-levels-big`.
- **One power too many.** Five new monsters have powers 0 to 4, not 0 to 5. Let them run `three-levels-big`: the extra monsters add to the total one level later.
- **One level too many.** Level 1 is already there, so only `levels - 1` rounds are played. Let them run `min-levels`.

## Prerequisites

- Loops over a list of counts.
- What a remainder is, and that you can take it after each addition.
