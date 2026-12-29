## Pattern

Dynamic programming from both ends of a row at once. The state is the two colours of the newest pair, and there are only six.

## Key insight

The mirror rule makes houses `i` and `n - 1 - i` one unit. Taken as pairs from the outside in, each pair is limited only by the pair just before it. So the least total for each of six ways to colour a pair is all the next pair needs.

## Questions that lead there

1. Show `question`. If house 0 gets colour 2, which other houses does that limit?
2. Suppose there were no mirror rule. Walking from the left, what would you keep for the houses so far?
3. Show `left-to-right`, then step through it. What had the last total forgotten? What would it have to remember to get this right?
4. Show `fold`, only the row. Which rule reaches the furthest? Is there an order of painting where every rule stays short?
5. Show the folded row, then the next pair. Which houses do you have to look at to paint the purple pair?
6. In how many ways can one pair be coloured?
7. Show `one-pair` at its start. Why are the outer pair's totals just two costs? Step once. Why are those three totals crossed out?
8. When the smallest total above is crossed out, what do you build on? Step through the rest.
9. Show `inward`, then step through it. Which lines of totals can you throw away?
10. Which total is the answer? How large can it get?

## Traps

- **Forgetting the mirror rule.** Ask: "Which house has the same colour as the first one? Is it allowed to?" Let them run `mirror-trap`: it gives 4, not 12.
- **Keeping only the cheapest way for each pair.** Ask: "What does that choice force on the next pair?" Let them run `example-2`: it gives 18, not 16.
- **Checking the neighbour on one side only.** Each new pair has two neighbours outside it, one at each end. Let them run `example-2`: comparing only the left houses gives 12, not 16.
- **Comparing the wrong neighbours.** The left house stands next to the outer left house, not the outer right one. Let them run `example-3`: comparing them crosswise gives 11, not 9.
- **Adding in 32 bits.** Ask how large the total can get. Let them run `large-flat`, where the answer is 10 billion.

## Prerequisites

- Loops over a list of rows, and two positions that move toward each other.
- Keeping a best total for each choice the last item can have.
- Knowing when a sum needs a 64-bit integer.
