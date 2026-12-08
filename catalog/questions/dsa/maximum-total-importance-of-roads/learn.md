## Pattern

A fixed set of values is handed out to items, and each item's value is multiplied by a count. Decide which item should get which value by comparing the counts.

## Key insight

A city's value is added once for each road that touches it. So a city with more roads should get a bigger value. Matching the largest values with the largest counts gives the largest total.

## Questions that lead there

1. If a road joins two cities, how many times is each city's value added to the total?
2. Suppose one city has more roads than another. Which of the two should get the larger value?
3. Does the choice for one city change what is best for another?
4. How can you rank the cities by how many roads they have?
5. Once they are ranked, which values go to which cities?

## Traps

- **Giving the hub the smallest value.** Ask which city's value is added more often. Let them run `star-hub`.
- **Counting each road for one city only.** Ask how many cities each road adds to. Let them run `first-end-trap`.

## Prerequisites

- Counting how many items touch each one.
- Sorting items by a key.
