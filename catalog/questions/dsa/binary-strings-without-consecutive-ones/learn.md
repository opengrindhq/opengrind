## Pattern

Count strings by their last character, and carry those counts from one length to the next. This is dynamic programming over the length, with two states.

## Key insight

Whether a character may be added depends only on the last character. A 0 can follow anything, and a 1 can follow only a 0. So two counts, strings ending in 0 and strings ending in 1, are enough to get the same two counts for the next length.

## Questions that lead there

1. Show `question`. Why don't the red strings count?
2. Can you list the valid strings of length 3? How could you get them from the strings of length 2?
3. Which strings can take a 0 at the end? Which can take a 1?
4. Show `grow`, then step through it. Why are some boxes in the last column crossed out?
5. Could a valid string be missing from this list? Cut off its last character: what is left?
6. How long would this list be for length 42? What makes that a problem?
7. When we added a character, which part of the string did we look at? So what do we need to remember about the strings?
8. Show `two-counts`, then step through it. Which pink cells does the top count read, and which does the bottom one read?
9. Both counts read the old column. What goes wrong if you overwrite one of them first?

## Traps

- **Overwriting a count too early.** Ask which value the ending-in-1 count should copy, the old one or the new one. Let them run `example-2`, where that returns 4.
- **Forgetting the modulo.** Ask how big the count gets. Let them run `wrap-around-43`.
- **One loop pass too many.** Ask how often the loop should run for length 1. Let them run `single-digit`, where that returns 3.
- **Writing out every string.** Ask how many there are for length 42. Let them run `length-42`, which is too slow for it.

## Prerequisites

- A loop that carries two values from one pass to the next.
- The remainder, and that you may take it after each addition.
