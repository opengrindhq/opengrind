## Pattern

Double and add, also called Russian peasant multiplication: halve the problem by letting one doubled copy stand for every equal pair.

## Key insight

All the copies of `m` are equal, so one doubling gives the worth of every pair. Each call leaves half as many copies. A copy with no partner is kept back and added on the way back up.

## Questions that lead there

1. Show `question`. What does `m × n` mean, if you may only add?
2. How would you work it out with no cleverness at all? Show `one-at-a-time`, then step through it.
3. How many additions is that when `n` is a hundred million?
4. The copies are all the same. If you work out `m + m` once, which other pairs do you now know?
5. Nine copies can't all pair up. What do you do with the one that has no partner? Show `pair-up` and take the first step.
6. What is left to add up now? How is that like the question you started with? Step to the end.
7. Look at the copies kept back. What do they add up to, and why was none lost?
8. Which shift doubles a copy? Which shift gives the number of pairs? How do you see that a count is odd?
9. If a function calls itself for the pairs, what must it still do when the answer comes back? Show `down-and-back`, then step through it.
10. Which count needs no further call, and what does it return?
11. About how many calls does a count of a hundred million need?
12. The product may be far above 1000000007. When can you reduce, and why does that not change the remainder?

## Traps

- **Never reducing.** Small products look right, and large ones come back raw. Let them run `both-max`.
- **Losing the copy with no partner.** Halving an odd count rounds down. Ask where the extra copy went, then let them run `big-by-one`.
- **Adding the first copy each time.** A later call keeps back a doubled copy, not the one it all began with. Let them run `one-by-two`.
- **Adding one copy at a time.** The answer is right, but it takes one addition for each copy. Ask how many steps `one-by-big` takes: 100,000,000 additions, against 27 calls that halve the count. In Python it runs past the time limit. A compiled language may still finish, so compare the steps, not the clock.

## Prerequisites

- A function that calls itself, and what stops it.
- Odd and even numbers, and halving that rounds down.
- What a remainder is.
