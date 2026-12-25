## Pattern

Totals kept by key in a hash map, where one input item adds to several keys.

## Key insight

A record adds its count to every name that ends its domain. Keep one running total per name in a hash map, so each name's total is one lookup away, whatever record it came from.

## Questions that lead there

1. Show `question`. Take the first record alone. Which names does a visit to it count toward?
2. How do you get those names from the domain's letters? Where do you cut?
3. The second record comes in. Which totals change, and which stay as they are?
4. With only a list of names and totals, how would you find the one to change? Show `scan-names`, then step through it.
5. In the last step, which names were read just to be passed over?
6. What would let you go straight to a name's total? Show `one-lookup`, then step through it.
7. What should a name's total be just before its first visit is added?
8. When the last record is done, why is every total complete?

## Traps

- **Storing the count instead of adding it.** Ask: "What did this name already hold?" Let them run `two-tops`.
- **Counting only the full domain.** Ask which shorter names end it. Let them run `single-three-parts`.
- **Counting the full domain and the last part, but not the middle.** Let them run `shared-parent`.
- **Matching a name anywhere in a domain.** A name must end the domain, not only be inside it. Let them run `look-alike-names`.

## Prerequisites

- Splitting a string at a character, and turning text into a number.
- A hash map: storing a value under a key and looking it up.
