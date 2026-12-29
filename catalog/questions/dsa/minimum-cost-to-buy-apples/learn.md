## Pattern

One spread from many starting points at once: every city starts with its own price, and the smallest total waiting is always passed on next.

## Key insight

A city's answer is its own apple price, or a neighbour's answer plus the round trip over the road between them. The smallest total still waiting can't be beaten, so it is final and safe to pass on.

## Questions that lead there

1. Show `question`. If you start in city 0 and buy in city 1, what do you pay?
2. How many times is each road's price paid, counting both ways? Show `one-trip` and step through it.
3. With no cleverness, how would you find the answer for one city? And for all of them? Show `every-trip`, then step through it.
4. How many trips did that price, and how many did we need? What happens with 100,000 cities?
5. The best trip from city 0 begins by crossing to city 1. What is the best thing to do from there?
6. So what does city 0 need to know about city 1, and nothing more?
7. Before any travel, what total can every city already claim?
8. Which of those totals can no road ever improve? Why?
9. Pass that total to its neighbours. Which one is safe to pass on next? Show `spread`, then step through it.
10. Near the end some old totals come out. How do you know to skip them?

## Traps

- **Paying only for the way back.** Ask: "Which price do you pay on the way out?" Let them run `return-only-trap`: charging each road k times gives 1, and the answer is 2.
- **Looking only one road away.** Checking each city against its direct neighbours misses an apple further off. Let them run `far-cheap-apple`: city 0 would stay at 50, and the answer is 10.
- **Starting only from the cheapest apple.** A dearer apple nearby can win, and some cities have no road to the cheapest one. Let them run `no-roads`: every city needs its own starting total.
- **Starting every city at zero.** Then nothing ever falls and every answer is zero. Ask what a city pays with no travel at all, and let them run `two-cities`.

## Prerequisites

- Graphs stored as a list of neighbours for each city.
- Dijkstra's algorithm from one starting point, with a min-heap.
