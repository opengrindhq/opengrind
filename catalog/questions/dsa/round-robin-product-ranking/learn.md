## Pattern

Sort each list, then take from the lists in turn when each can run out at a different time. Keep a queue of the lists that still have something to give.

## Key insight

The front company gives its best product left, then rejoins at the back only if it has more. So everyone gets one turn before anyone gets a second, and no turn is spent on an empty company.

## Questions that lead there

1. Show `question`. Which product does company 0 give first? Which product comes right after it?
2. What should you do to each company before any turn is taken?
3. Once the companies are sorted, which place does the first round read in each one? And the next round?
4. How many rounds are needed? Which company decides that?
5. Show `every-visit`, then step through it. What does a red place mean?
6. Why not stop when the first company runs out? Show `stop-at-shortest`, then step through it. Which products are lost?
7. Suppose one company has 99,000 products and 999 others have one each. How many visits find nothing?
8. A company has just given its last product. Does it ever need another visit?
9. A company has given a product and has more. Where should it wait, so that everyone else goes first?
10. Show `take-turns`, then step through it. Stop after company 0 gives 6. Why does it not come back?
11. Company 1 ends up alone. Does the code need a special case for that?
12. Which companies should join at the start, and in what order?
13. What do all the turns cost together? What costs more than that?

## Traps

- **Skipping the sort.** Ask which product a company gives first when its best one is listed second. Let them run `unsorted-company`.
- **Stopping when one company runs out.** Ask who takes the products still left in the longer companies. Let them run `uneven-lengths-trap`.
- **Letting an empty company join the queue.** Ask what the next read finds when that company reaches the front. Let them run `example-2`, and `no-products` for every company empty.
- **Sorting each round by rating.** The rating only orders products inside one company. The turns go by company number. Let them run `example-1`, where 7 comes before 8.
- **Removing a finished company from a list while looping over it.** The companies after it shift down by one, so the loop skips the next one. Let them run `example-4`.

## Prerequisites

- Sorting a list from highest to lowest.
- Queues: join at the back, leave from the front.
- Reading a list by position.
