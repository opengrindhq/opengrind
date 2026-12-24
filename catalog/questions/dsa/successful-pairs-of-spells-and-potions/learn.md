## Pattern

Sort one list once, then use binary search on it for each item of the other. Each search looks for where the matches begin, not for a value.

## Key insight

If a potion works with a spell, every stronger potion works too. So in the sorted potions, the ones that work are one tail at the end. Find the place where the tail begins, and the count is everything from there on.

## Questions that lead there

1. Show `question`. Which potions work with spell 10? Does the 3 count?
2. What would you do with no cleverness at all? Show `every-product`, then step through it.
3. How many products is that for 100,000 spells and 100,000 potions?
4. Suppose potion 6 works with spell 5. What do you know about potion 8, without multiplying?
5. How could we arrange the potions so that this helps? Show `tail`, then step through it.
6. What changes from one spell to the next, and what stays the same?
7. If you know where the blue part begins, how do you get the count?
8. Which potion should we test first to find that place? Show `search`, then step through it.
9. The middle potion works. Why do we keep its place? And why not when it fails?
10. Spell 2 has no potion that works. Where does its search end, and what count does that give?

## Traps

- **Leaving out an exact product.** Ask: "What should happen when the product equals success?" Let them run `trap-strict`.
- **Searching before sorting.** Ask how one look could rule out a whole side when the potions are in no order. Let them run `trap-unsorted`.
- **Starting hi at the last index.** Ask where the search should end when no potion works. Let them run `single-miss`.
- **Dividing and rounding down.** Ask what 20 divided by 8 becomes, and whether that potion is strong enough. Let them run `typical-mix`.
- **Multiplying in 32 bits.** In C++ or Java, ask how large a product can get. Let them run `value-limits-pair`.
- **Sorting the spells too.** Ask which spell each count then belongs to. Let them run `decreasing-spells`.

## Prerequisites

- Sorting a list, and what it costs.
- Integer division, for a middle that is rounded down.
- A loop that ends when two positions meet.
