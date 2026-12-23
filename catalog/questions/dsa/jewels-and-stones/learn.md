## Pattern

Put the values you will ask about into a set once, then settle each item with one lookup.

## Key insight

Every stone asks "is this letter a jewel?", and the jewels never change. Put them in a set first, and each stone needs one lookup instead of a walk along all the jewels.

## Questions that lead there

1. Show `question`. How would you decide whether one stone is a jewel, with no cleverness at all?
2. Show `search-each`, then step through it. When can a search stop early, and when must it compare the stone with every jewel?
3. Look at the two R stones. What did the second search learn that the first one hadn't?
4. If there were many more jewels and stones, how would the number of comparisons grow?
5. The jewels are the same for every stone. What could you prepare once, before looking at any stone?
6. Show `ask-the-set`, then step through it. What do the first four steps pay for?
7. When the set says no, which comparisons does that one answer settle?
8. The second R stone is the same type as the first. Should it count again?
9. Why does the t get a no, when T is a jewel?

## Traps

- **Lower-casing both strings.** Ask: "Is a capital A the same type as a small a here?" Let them run `case-trap`.
- **Counting types instead of stones.** Ask: "If you put the stones in a set too, what happens to three stones of one type?" Let them run `count-not-kinds`.

## Prerequisites

- Walking a string letter by letter.
- Sets: adding a value, and asking whether a value is in one.
