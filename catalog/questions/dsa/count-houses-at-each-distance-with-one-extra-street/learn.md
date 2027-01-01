## Pattern

Split the pairs into groups whose distances run in order, then add each run with a difference array.

## Key insight

A tail house `d` streets from its end of the ring is `d + t` from a ring house `t` streets round. So a whole tail fills the distances `t + 1` to `t + size`, one house each. That run needs only two changes.

## Questions that lead there

1. Show `question`. How far is house 2 from house 7, and which way did you go?
2. How would you get every distance with no cleverness at all? Show `every-walk`, then step through it.
3. How many walks is that for 100,000 houses, and how long is each one?
4. In the last grid, compare the rows of houses 3 and 4 up to column 3. Why is row 4 just row 3 plus one?
5. What shape do houses `x` to `y` make with the extra street? Which houses are outside it?
6. On a ring, how many houses are `gap` streets from you? When is it only one? Show `round-the-ring`, then step through it.
7. A tail and its own end: what do they look like, if you forget the rest? How many pairs sit at each distance?
8. Take one ring house. What distances do the houses of a tail have to it, in order?
9. How could you record that run without writing every number in it? Show `tail-to-ring`, then step through it.
10. Now one house in each tail. What is the short way, and what does it add? Show `tail-to-tail`, then step through it.
11. What is left of all this when `x` and `y` are the same house?

## Traps

- **Building the ring when both ends are the same house.** Ask how far house 2 is from house 4 when the extra street joins 3 to itself. Let them run `same-house-shortcut`.
- **Counting the opposite house twice.** On an even ring, both ways round end at the same house. Let them run `four-ring-two-tails`.
- **Forgetting the extra street between the tails.** Ask them to walk from house 1 to house 9 and count. Let them run `four-ring-long-tails`.
- **Counting each pair once.** The answer counts both orders. Let them run `two-houses`.
- **Assuming the first house given is the smaller one.** Let them run `reversed-ends`.

## Prerequisites

- Breadth-first search on a graph.
- Running totals over a list.
