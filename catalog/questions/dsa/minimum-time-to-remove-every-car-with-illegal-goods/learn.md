## Pattern

Dynamic programming from both ends: the least time for every left part and every right part, then the cut where they add up to the least.

## Key insight

Cut the train between the cars taken from the left end and those taken from the right end. Neither part affects the other. In a left part, the last car either leaves by the left end, and so does every car before it, or it costs 2 with illegal goods and nothing without.

## Questions that lead there

1. Show `question`. What does the last car cost to remove? What about the third one?
2. To take the second car from the left end, what has to happen to the first?
3. Which cars does any plan take from the ends, and what does it pay for the rest? Show `one-plan` up to the middle.
4. How would you find the best plan with no cleverness? How many pairs is that for 200,000 cars?
5. Now cut the train between the two ends. Does the left part need to know anything about the right part? Show the last step of `one-plan`.
6. You know the cheapest time for the first two cars. The third joins. What are its two cases? Show `left-part`, then step through it.
7. At the third car, why does taking a clean car help?
8. What changes for the right part? Show `right-part`, then step through it.
9. Where should the cut go? Show `every-cut`, then step through it.
10. Why does the total stay the same while the cut moves through the middle?

## Traps

- **Paying 2 for every illegal car.** Ask: "The last car stands at the end. What does it cost?" Let them run `clean-then-one`.
- **Stopping at the first clean car.** Taking cars from an end only while they hold a 1 misses the plans that take a clean one too. Ask what stands in front of the first illegal car. Let them run `example-1`.
- **Charging 1 for a car in the middle.** Ask how that car got to the end, and who paid for the cars in front of it. Let them run `block-middle`.
- **Leaving out the first and last cut.** A train of one car has no other cuts. If the lowest total starts at infinity, it stays there. Let them run `single-illegal`.

## Prerequisites

- Filling a list where each entry comes from the one before it.
- Reading a string from the right with an index.
