## Pattern

Running counts (prefix sums) with a hash map from counts to the cut where they appeared. A condition on a piece becomes a lookup of one earlier cut.

## Key insight

A fair piece holds exactly half of each letter. Its counts are the counts at its second cut minus the counts at its first cut. So at each second cut we know exactly which counts the first cut must have, and we look that cut up.

## Questions that lead there

1. Show `question`. If Alice and Bob get the same letters, how much of each letter does Alice get?
2. If Alice has half of each, what does Bob have? Do you need to check his part?
3. How would you find the cuts with no cleverness at all? Show `every-piece`, then step through it.
4. One piece had the right number of `a`. Why was it not fair?
5. How much counting is that for 100,000 letters? Which letters are counted again?
6. Say you know how many `a` and `b` come before each cut. How do you get the counts of the piece between two cuts?
7. Now the second cut is fixed. What counts must the first cut have? Show `earlier-cut`, and step until a column turns green.
8. Another fair piece turns up later, in orange. Why do we keep the green one?
9. Why must cut 0, with counts 0 and 0, be stored too?
10. How long is every fair piece? Could you use that to store less?

## Traps

- **Matching only the count of a.** Ask: "How many b are in the piece you found?" Let them run `leading-a-trap`.
- **Giving Alice the front half.** The length is right, but the letters may not be. Let them run `b-then-a`.
- **Leaving out cut 0.** A piece that starts at the front needs counts 0 and 0. Let them run `example-1`.
- **Looking up the counts at this cut.** Ask: "What should be left after you take away Alice's half?" No earlier cut has the same counts, so nothing is ever found.

## Prerequisites

- Running totals, also called prefix sums, over a string.
- A hash map, for looking up a key in constant time on average.
