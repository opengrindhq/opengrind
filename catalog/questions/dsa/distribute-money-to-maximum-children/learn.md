## Pattern

Greedy with a division. Work out the most eights the money could pay for, then check whether the last dollars can be placed.

## Key insight

Once every child holds 1 dollar, each 8 costs exactly 7 more. So the number of whole sevens in the spare dollars is the most eights any split can have. Only two cases fall short: one child stuck at 4, and more money than places.

## Questions that lead there

1. Show `question`. Can you hand out all 15 dollars so that one child holds 8? Can both?
2. How many ways are there to split 200 dollars among 30 children? Do we need to see them all?
3. What must every child hold, whatever the split? When is there not enough money for that?
4. Show `fill-rows` at its start, then step once. How much more does a child need to reach 8? How many times does the spare money hold that?
5. Step to the end of `fill-rows`. Why can no split have more eights than that?
6. Show `stuck-at-four` and step until Dee holds 4. Who else could take the dollars left over? What is the cheapest way out?
7. Show `shared-out` at its start. 3 dollars will be left over again. Must a child leave 8 this time? Then step to the end.
8. Show `too-many-dollars` and step until every row is full. Where can the dollars in the strip go, and how many children must leave 8?

## Traps

- **Leaving the last child with 4.** Ask: "What does each child hold in your split?" Let them run `four-dollar-trap`.
- **Keeping everyone at 8 when there are extra dollars.** Ask: "Have you handed out every dollar?" Let them run `excess-money`.
- **Taking one off whenever 3 are left over.** Ask: "Is there only one child who can take them?" Let them run `rem-three-multiple-remaining`.
- **Answering 0 when there is too little money.** Ask: "Can 2 dollars go to 3 children? Does any split follow the rules?" Let them run `cannot-give-one`.

## Prerequisites

- Whole-number division and its remainder.
- Joining comparisons with "and".
