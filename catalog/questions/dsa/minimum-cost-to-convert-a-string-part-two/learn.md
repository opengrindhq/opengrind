## Pattern

Cheapest chains between every pair of texts, then the best way to cut a string into pieces, with a prefix tree to find the pieces.

## Key insight

Two operations share all their positions or none. So the string splits into stretches side by side that never affect each other. Each stretch has one price, the cheapest chain of rules between two texts, and the best cost to reach a cut builds on the best cost to reach an earlier one.

## Questions that lead there

1. Show `question`. Which letters must change, and which rules touch them?
2. What if we search over whole strings and always go on from the cheapest one? Show `overlap`, then step through it.
3. Look at the last two rows. Which positions did each rule write, and is that pair allowed?
4. So if two operations can't partly overlap, what does the string look like once all of them are drawn on it?
5. Take one stretch alone. It starts as `bc` and must end as `xy`. How many ways are there to do that? Show `chains`, then step through it.
6. Why does the first price drop when `pq` is the stop? Why does nothing change when `d` is?
7. Every stretch now has a price. Say you know the least cost to put the first 3 letters right. How does that help with 4 letters?
8. Show `cuts`, then step through it. What does one box hold, and where does its number come from?
9. Why does nothing start from box 2?
10. From start 1 we cut out `bc`, then `bcd`. Which letters did we read twice?
11. How could one walk find both? Show `walks`, then step through it.
12. The walk from start 0 stops after one letter. Why is it safe not to read further?

## Traps

- **Pricing a stretch by one rule.** Ask: "Could the text it becomes be changed again?" Let them run `single-letter-chain`: no single rule fits, but two in a row cost 2.
- **Using a rule anywhere it fits.** Ask which positions the last two operations share. Let them run `abcd-to-axyz`: a search over whole strings returns 6, not 12.
- **Starting the next stretch inside the last one.** Ask where the next piece may begin. Let them run `partial-overlap-forbidden`: the two cheap rules share the middle letter, so the answer is 51, not 2.
- **Always taking the longest stretch.** Ask whether two short pieces could cost less. Let them run `overlap-choice`: the long rule costs 10, the two letters 5.
- **Forgetting letters that already match.** Ask what a letter costs when no rule mentions it. Let them run `same-no-change`: the answer is 0, not -1.
- **Adding in 32 bits.** Ask how large the total can get. Let them run `max-size-long-chain`: 3 billion doesn't fit.

## Prerequisites

- Shortest paths between every pair of points in a small graph.
- One-dimensional dynamic programming over the positions of a string.
- A prefix tree: adding words and walking down letter by letter.
