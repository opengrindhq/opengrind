## Scan every heater for every house

A house is warm when any heater reaches it, so only its nearest heater matters. But the heaters come in no order, so we don't know which one that is.

The simplest way is to measure them all. For each house, take the distance to every heater and keep the smallest.

That gives one distance per house. The radius has to cover the worst of them, so the answer is the largest.

The picture below measures the first example, one pair at a time. Each row of the grid is a house. Its last box holds the house's nearest distance.

<figure data-figure="every-distance"></figure>

This is correct, because no pair is skipped. But 30,000 houses and 30,000 heaters make 900 million distances. For `n` houses and `m` heaters that is O(n·m) time and O(1) space.

Most of that work is wasted. A house at one end of the road is measured to heaters at the other end.

## Sort the heaters and look up each house

Put the heaters in order along the road. Now a house falls somewhere among them, with one heater just before it and one at or just after it.

Every other heater is behind one of those two, so it is no nearer. At most two distances settle each house.

The picture below shows this on the fourth example. Watch how many heaters are crossed out without being measured.

<figure data-figure="neighbours"></figure>

A house at either end of the road has a heater on one side only. The code treats the missing side as endlessly far away, so the smaller gap is always the real one.

What's left is to find where a house falls. We look for the first heater at or past it, and compare the house with the middle heater.

- If that heater is at or past the house, it may be the first one. Nothing after it can be.
- If it is before the house, neither it nor anything before it can be the first.

Either way, about half the places are gone. Repeating this until one place is left is called binary search. The picture below runs it for each house of the same example.

<figure data-figure="search"></figure>

### Why it's correct

Every heater before `lo` is known to be before the house. Every heater from `hi` on is known to be at or past it. When `lo` and `hi` meet, that place holds the first heater at or past the house. The heater before it is the last one on the other side.

One of those two is the nearest, so each house gets its true distance. Taking the largest warms every house. Any smaller radius would leave the worst house cold.

### Three traps

**Looking at one side only.** For a house at 5 with heaters at 1 and 6, looking only left gives 4, but the answer is 1. The test `left-trap` catches it. The mirror mistake fails on `right-trap`.

**Forgetting the ends.** When a house is past every heater, `lo` ends at `m`, and there is no heater at that place. Reading it anyway goes outside the list. The test `far-end` has such a house, at 50 with one heater at 2.

**Keeping the smallest distance.** Each house wants its smallest distance, but the road needs the largest of those. On `mid-gap`, keeping the smallest gives 2 instead of 8, and the house at 20 stays cold.

### Cost

Sorting takes O(m log m) time. Each of the `n` searches takes O(log m), which is about 15 looks for 30,000 heaters. The total is O((n + m) log m) time. The sorted copy takes O(m) space.
