## Pattern

Count the copies of each letter, then settle the letters greedily from the lowest to the highest.

## Key insight

Swaps can build any order, so only the number of copies of each letter matters. No move takes a letter down, so the lowest letter's surplus has to rise, in whole bunches of k. It becomes copies of the next letter, and the same argument holds there.

## Questions that lead there

1. Show `question`. How would you solve it by trying moves? How many orders can ten different letters have?
2. Show `moves`, then step through it. What does a swap change about the copies of each letter? What does a raise change?
3. So what is left to compare between the start and the target?
4. Which letter would you look at first? Can any move make another copy of it?
5. Show `short`, then step through it. What happens when we have fewer copies than the target needs?
6. Now say we have more copies of letter a than the target needs. Where can the surplus go? Does its size matter?
7. Show `settle`, then step through it. What does letter b have once the bunch has risen? Did we choose anything?
8. If every letter passes, how would you make the target with real moves?
9. What goes wrong if we never check the size of a surplus? Show `lone-copy`. What if we forget the copies that rose? Show `no-raise`.
10. Can a surplus ever be left at z? Think about the lengths of the two strings.

## Traps

- **Comparing position by position.** Ask: "Can a swap put this letter somewhere else?" Let them run `mixed-duplicates`.
- **Raising any surplus.** Ask: "Can one copy rise alone when k is 2?" Let them run `bunch-trap`.
- **Forgetting raised copies.** Ask: "What letter is an a after it is raised?" Let them run `no-carry-trap`.
- **Raising a copy only once.** Ask: "Can a copy that rose from a to b rise again?" Let them run `carry-chain`.
- **Going round from z to a.** Ask: "Which move could turn a z into an a?" Let them run `single-down`.

## Prerequisites

- Counting items with an array of 26 places or a map.
- Remainders: what it means for a number to be a multiple of k.
