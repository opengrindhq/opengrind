## Pattern

Group by key in one pass: keep a running total and a running best for each creator, then pick the winners.

## Key insight

One read of the list settles both facts about a creator. A video adds its views to the total, and it replaces the best video only with more views, or the same views and a smaller id.

## Questions that lead there

1. Show `question`. Who made the video with the most views? Is that enough to call them the most popular?
2. How would you work out one creator's popularity by hand? How often would you read the list to do that for everyone?
3. Each video belongs to one creator. What could you keep for each creator so that one read is enough?
4. Show `read-once` at its start, then step to the second video by nia. What happens to the total? Which id should be kept, and why?
5. Step on to the second video by raj. What decides this time, the views or the id?
6. Before the last step, ask: `h` comes before `w` in the alphabet. Does it replace it? Then step.
7. An id is crossed out. Could it ever come back as the answer? Do its views still matter?
8. Could you have named the most popular creator halfway through the list?
9. Show `pick-winners`, then step through it. Why check every creator and not stop at the first winner?
10. What does all this cost for 100,000 videos?

## Traps

- **Ranking creators by their biggest single video.** Ask what popularity adds up. Let them run `sum-beats-single`, where three small videos beat one big one.
- **Keeping the first of the tied videos.** Ask which id wins when the views are equal. Let them run `tie-break-trap`.
- **Comparing ids before views.** Ask whether the smallest id matters if that video has fewer views. Let them run `letters-tie`.
- **Reporting one winner.** Ask how many creators can share the highest total. Let them run `two-tied-creators`.
- **Starting the best at 0 views and waiting for more.** Ask what happens to a creator whose videos all have 0 views. Let them run `all-zero`.
- **Totals in 32 bits.** Ask for the largest total one creator can reach. It is 10 billion, so C++ and Java need a 64-bit total. The tests may still pass without it, so raise it yourself.

## Prerequisites

- Hash maps: looking up, adding and changing an entry by its key.
- Comparing two words in alphabetical order.
- Keeping a running maximum in a loop.
