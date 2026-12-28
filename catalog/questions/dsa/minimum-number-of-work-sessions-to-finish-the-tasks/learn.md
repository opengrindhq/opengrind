## Pattern

Bitmask dynamic programming: add one task at a time, and keep the best state for each set of finished tasks.

## Key insight

Once the same tasks are finished, only two numbers matter: how many sessions were used, and how full the latest one is. Fewer sessions wins, and on a tie the emptier latest session wins. So one pair for each set is enough.

## Questions that lead there

1. Show `question`. Which tasks can share a session? Which one has to be alone?
2. What if you always took the longest task first, with one session open? Show `longest-first`, then step through it.
3. Where was the room that the last task needed? What did the rule do with it?
4. How could you be sure to find the best plan, however slow it is? How many orders do 14 tasks have?
5. Show `two-orders` up to A and B finished. What is the same in both plans, and what is different?
6. Now add C. Which plan would you keep, and could you ever regret dropping the other?
7. What if one plan had used fewer sessions, but its latest one was full? Which would you keep then?
8. So what is worth remembering for each set of finished tasks? Show `finished-sets`, then step through it.
9. Stop at the first crossed-out number. What did it lose to, and why is that safe?
10. How would you write a set of tasks as one number? Why does going up through the numbers work?

## Traps

- **Longest first, with one open session.** Ask: "Could an earlier session still take a shorter task?" Let them run `next-fit-trap`.
- **Longest first, into any session with room.** Ask whether the two longest tasks belong together just because they fit. Let them run `fit-decreasing-trap`.
- **Keeping whichever state came first.** Ask: "Both used two sessions. Which one has more room for the next task?" Let them run `fit-decreasing-trap`.
- **Overwriting a state without comparing.** The last way into a set isn't always the best. Let them run `next-fit-trap`.
- **Starting with zero sessions.** The first task then joins a session nobody counted. Let them run `example-1`.
- **Refusing a task that fills a session exactly.** Ask what "at most" allows. Let them run `example-2`.

## Prerequisites

- Subsets and bits: a set of up to 14 items as a number, and how to test or add one item.
- Dynamic programming, where each state keeps its best answer so far.
