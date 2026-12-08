## Pattern

Scan the string once and keep the best cost for each state you could be in, instead of trying every cut.

## Key insight

Each a either goes, or stays and forces every b before it to go. So the only things to remember are the number of b's seen and the cheapest cost so far.

## Questions that lead there

1. In a balanced string, what does the order of the surviving characters look like?
2. Pick a boundary. What has to be deleted on each side of it?
3. When the boundary moves past an a, how does the cost change?
4. When it moves past a b, how does the cost change?
5. Each a you meet has two options. What does each option cost?
6. What single count about the b's do you need to make that choice quickly?

## Traps

- **Matching only neighbours.** Ask: "Does a b clash only with the a directly after it?" Let them run `three-b-then-three-a`.
- **Deleting every b that has an a after it.** Ask: "Could deleting one a fix many clashes?" Let them run `every-b-trap`.

## Prerequisites

- Prefix counts over a string.
- Keeping a running value during one pass, and taking the smaller of two choices.
