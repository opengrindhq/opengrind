## Pattern

Sort, then make one pass. Each purchase frees a fixed run of types, so buy the smallest flower that isn't free yet.

## Key insight

Some purchase has to free the smallest flower left. Buying its own type reaches furthest up, and everything below it is free already, so that choice is always safe.

## Questions that lead there

1. Show `question`. If you buy the 9, which flowers do you get? Why not the 14?
2. What if you read the list in order and buy whatever isn't free yet? Show `list-order`, then step through it.
3. Why didn't buying the 5 help with the 1? Which flower should you deal with first?
4. Show `choice` at its first stage. The 6 is the smallest flower left. Which purchases could free it?
5. Show the next two stages. Which of those purchases reaches furthest up? Does it lose anything by starting higher?
6. How do you always have the smallest flower left at hand?
7. After buying it, which flowers can you step past? Show `walk`, then step through it.
8. Look at the green flowers at the end. Could one purchase ever free two of them? What does that say about the answer?

## Traps

- **Reading in the order given.** Ask: "Does buying the 5 first help with the 1 that follows?" Let them run `unsorted-trap`.
- **Paying for each different type.** Ask: "What does one purchase free besides its own type?" Let them run `repeat-types-trap`.
- **A reach of three.** Ask exactly which types a purchase at zero frees. Let them run `four-apart-trap`.

## Prerequisites

- Sorting a list and walking it in order.
- Saying why a choice is safe, at least informally.
