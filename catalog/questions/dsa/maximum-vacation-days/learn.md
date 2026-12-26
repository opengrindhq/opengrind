## Pattern

Dynamic programming over weeks and cities. Go week by week, keeping the best total for each city you could be in.

## Key insight

What you can do next depends only on the city you are in, not on how you got there. So of all the plans in the same city after the same week, only the one with the largest total matters.

## Questions that lead there

1. Show `question`. You start in city 0. Which cities can you be in for week 0, and what does each give?
2. Is it enough to go where this week pays most? Show `greedy`, then step through it. What did the green trip give up in its first week, and what did that buy?
3. If no week can be judged alone, how would you find the best trip with no cleverness? Show `every-plan`, then step through it. How is each answer made from the ones under it?
4. Which question is asked twice there, and why does it get the same answer? How many plans could 100 cities and 100 weeks make?
5. Two plans are in the same city after the same week, with different totals. Can the smaller one ever catch up?
6. So what is the least you must remember for each city between weeks?
7. Show `best-totals`, then step through it. In week 1, two totals arrive at city 1. Which one stays? What about in week 2?
8. Why are some cities crossed out and skipped?
9. After the last week, where is the answer? How much work was one week?

## Traps

- **Going where this week pays most.** Ask: "Where can you go next from that city?" Let them run `greedy-trap`.
- **Forgetting to stay.** Ask: "Can you spend another week in the city you are in?" Let them run `stay-put-best`.
- **Counting an unreached city as 0 days.** Ask: "Could you really be there on that Monday?" Let them run `unreachable-city`.
- **Changing the totals while still reading them.** Then one week's days are counted again and again. Let them run `full-sevens` and ask why the new totals need a list of their own.
- **Reading only one city at the end.** The trip may end anywhere. Let them run `one-week-many-cities`.

## Prerequisites

- Nested loops over a grid.
- Recursion, enough to follow a tree of choices.
