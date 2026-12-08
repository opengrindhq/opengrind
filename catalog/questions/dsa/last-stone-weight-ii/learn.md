## Pattern

Choose which stones form one side of a split, so the two sides come out as even as possible. The choice is a yes-or-no for each stone, and the table tracks which totals are possible so far.

## Key insight

Each smash puts opposite signs on the two stones it uses, so the final weight is the absolute value of a signed sum of the weights. The best signs give the smallest gap between two groups. That gap is the overall total minus twice the largest group total that is at most half the total. A table of reachable group totals finds that total.

## Questions that lead there

1. How many ways are there to give 30 stones a sign each?
2. What does one smash do to the signs of the two stones it uses?
3. If the stones split into two groups, what is the last stone's weight in terms of the groups?
4. Which group total would make the gap smallest?
5. How can you record every group total you can reach, one stone at a time, without checking all the groups?

## Traps

- **Smashing the two heaviest.** Ask whether the smash that looks best now leaves the best final stone. Let them run `smash-trap`.
- **Dealing stones to the lighter pile.** Ask whether that greedy split is always the most even. Let them run `pile-trap`.
- **Using one stone twice.** Ask what happens to the table if the sums go upward. Let them run `reuse-trap`.
- **A single stone.** Ask what the answer is when nothing can be smashed. Let them run `single-stone`.

## Prerequisites

- Arrays and loops over them.
- Boolean tables indexed by a total.
- The idea of a greedy choice and why it can fail.
