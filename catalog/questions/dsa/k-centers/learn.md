## Pattern

Try all groups of a fixed size, using the bits of a number to say who is in the group.

## Key insight

A server can only be judged together with the others. With at most 12 cities there are at most 4,096 groups, so we can score each one exactly.

## Questions that lead there

1. Show `question`. If there were one server, how would you choose its city?
2. Now take two servers. Show `score-group` up to the two servers. How far is each city from its nearer server?
3. Which of those distances should be the group's score, and why not their average? Show the rest of `score-group`.
4. Would you place the servers one at a time, best first? Show `one-at-a-time`, then step through it.
5. Which pair did that shortcut never try, and why?
6. With 12 cities, how many ways are there to say yes or no to a server in each?
7. How could counting from 1 upward list those groups? Show `number-groups`, then step through it.
8. Which numbers do we skip, and what would go wrong if we didn't?
9. Go back to the road. Show `every-pair`, then step through it. How do we know the best pair isn't missed?

## Traps

- **Placing servers one at a time.** The best single city can be in none of the best groups. Let them run `centre-trap`.
- **Skipping the size check.** A server in each city scores 0 and always wins. Let them run `example-1`.
- **Starting the best score at 0.** No score is below 0, so it never changes. Let them run `example-1`.
- **Using the farthest server in place of the nearest.** Each city takes the smallest distance in its row. The largest comes only after that, across the cities. Let them run `example-2`.

## Prerequisites

- Reading a square table of distances.
- The smallest and largest value of a list.
- Numbers in binary, and testing one bit with a shift.
