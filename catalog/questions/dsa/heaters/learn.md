## Pattern

Put one list in order, then use binary search on it for each item of the other. Each search finds the item's nearest neighbour. The answer is the worst of those distances.

## Key insight

With the heaters in order, a house has one heater just before it and one at or just after it. Every other heater is behind one of those two, so it is no nearer. At most two distances settle each house, and the radius is the largest of the results.

## Questions that lead there

1. Show `question`. Which heater warms the house at 6, and how far does it have to reach?
2. How would you find every house's nearest heater with no cleverness at all? Show `every-distance`, then step through it.
3. Why is the answer the largest of the nearest distances, and not the smallest?
4. How many distances is that for 30,000 houses and 30,000 heaters?
5. Say a house is at 9, with heaters at 3 and 6. Could the one at 3 ever be nearer?
6. So if the heaters stand in order, which ones are worth measuring? Show `neighbours`, then step through it.
7. What happens to a house before the first heater, or past the last one?
8. How do we find where a house falls, without walking past every heater? Show `search`, then step through it.
9. The middle heater is past the house. Why do we keep its place? And why not when it is before the house?

## Traps

- **Looking only to the left.** Ask what a house does when the heater on its right is nearer. Let them run `left-trap`.
- **Looking only to the right.** Ask what a house does when the nearest heater is behind it. Let them run `right-trap`.
- **Reading past the end.** Ask where the search ends when a house is past every heater, and what is stored there. Let them run `far-end`.
- **Keeping the smallest distance.** Ask which house would stay cold. Let them run `mid-gap`.
- **Searching before sorting.** Ask how one look could rule out a whole side when the heaters are in no order. Let them run `shuffled`.

## Prerequisites

- Sorting a list, and what it costs.
- Distance between two positions on a line.
- A loop that ends when two positions meet.
