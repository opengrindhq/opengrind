## Pattern

Sort, then two pointers from opposite ends: every step makes the one team that the weakest and strongest players left must share.

## Key insight

The weakest player's team can total at most weakest plus strongest. The strongest player's team can total at least that. Equal teams force both to be exactly that sum, so the two share a team. Set them aside, and the same holds for everyone left.

## Questions that lead there

1. Show `question`. Try it by hand. Which teams work, and what does each one add up to?
2. How could you work out that total before choosing any team?
3. You know the total. What does that tell you about one player's partner? Show `scan`, then step through it.
4. How many players might each step look at, with 100,000 of them in a bad order?
5. Take the players 1 to 8. Put the 1 and the 8 in different teams. What is the most the 1's team can total? What is the least the 8's team can total?
6. Can those two totals be equal? Show `forced`. So who must the 1 play with?
7. Set those two aside. Who is in the same position now?
8. What order makes both of them quick to find? Show `ends`, then step through it. Why are the crossed cells safe to skip?
9. What if a team misses the target? Show `no-split`, then step through it. Could a different earlier choice have saved it?

## Traps

- **Pairing neighbours.** Ask: "After sorting, add up the first two skills, then the last two. Are they equal?" Let them run `adjacent-trap`.
- **Never checking a team's total.** Ask what the code returns when a split is impossible. Let them run `no-split-odd-total`.
- **Checking only that the sum divides evenly.** Ask: "The skills are 1, 1, 1 and 5. Who can play with the 5?" Let them run `uneven-counts`.
- **A total kept in 32 bits.** Ask how large the answer gets with 100,000 players of skill 1000. In C++ or Java, let them run `all-thousand-100k`.

## Prerequisites

- Sorting a list of numbers.
- Two indices that move toward each other.
