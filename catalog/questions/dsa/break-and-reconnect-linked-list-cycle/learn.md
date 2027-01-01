## Pattern

One pass that keeps the position of the smallest value above a limit.

## Key insight

The loop is only the story. The task is to pick one node, and a node beats the best so far only if its value lies between the start value and that best.

## Questions that lead there

1. Show `question`. Which link gets cut, and which value do we compare the others with?
2. Which nodes could the last node link to? Do they have to be on the loop?
3. If the values were sorted, where would the one we want be? Show `next-up`, then step through it.
4. What did sorting cost, and how many of the sorted values did we use?
5. Say you have found one value above the start value. Which values could still beat it?
6. What happens to that gap when one does? Show `shrinking-gap`, then step through it.
7. Why can a crossed-out value never be the answer later on?
8. What should `best` hold before anything is found, and what does that give when nothing is above the start value?
9. What if the search began where the loop starts? Show `skipped-head`, then step through it.

## Traps

- **Searching only the loop.** Ask which nodes were never looked at. Let them run `answer-at-head`.
- **Comparing with the last node's value.** The last node is where the link leaves from, not the value to beat. Let them run `tail-value-trap`.
- **Returning the value, not its position.** Let them run `example-1`: the value is 4, and the answer is 3.
- **Returning 0 when nothing is above.** Position 0 is a real node. Let them run `nothing-above`, where the answer is -1.
- **Letting the start value count.** With "at least" in place of "greater than", the start node picks itself. Let them run `example-3`.
- **Using best as an index while it is still -1.** In Python that is the last value, with no error. Let them run `example-1`.

## Prerequisites

- Walking a list once with an index.
- Keeping the best item seen so far.
