## Pattern

Compare pairs of starting positions and keep the best match length. A table of pairs turns the quadratic check into a single sweep.

## Key insight

Two starts that match for some length also match for one less length, one step later. So each pair's match length is built from the pair one step later, and one table covers every pair.

## Questions that lead there

1. Write the brute force out loud. How many substrings does a 2000 letter string have?
2. Pick two starts. How far do they match? Where does that match stop?
3. If the letters at those two starts match, what is left to match after one step each?
4. Could that remaining match be stored and reused for another pair?
5. In which order do you need to fill the table so the reused value is ready?

## Traps

- **Looking only at neighbours.** Ask: "Do the two copies have to sit next to each other?" Let them run `far-apart-trap`.
- **Forbidding overlap.** Ask: "In the text aaa, how many copies of aa are there?" Let them run `all-same-overlap`.
- **Running out of letters.** The last start has no partner after it. Let them run `short-no-repeat`.

## Prerequisites

- Nested loops over string positions.
- Thinking about what a substring match means.
