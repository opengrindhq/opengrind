## Pattern

Build an order by inserting items one at a time, where each insert position is fixed the moment the item is placed.

## Key insight

Place the tallest people first. When someone is placed, every person already placed is at least as tall, so their count is just the number of people that must stand in front of them. Shorter people placed later never change that count.

## Questions that lead there

1. Who is the tallest person in the queue? Who can stand in front of them?
2. Does a shorter person ever change the count for a taller one?
3. So which people's places can you fix first?
4. When you place someone, how many people already placed are at least as tall as they are?
5. If two people are the same height, which one has to be placed first?
6. What index in the queue you are building matches that count?

## Traps

- **Placing the shortest person first.** Ask who is already in the queue when that person goes in. Let them run `shortest-trap`.
- **Ordering equal heights the wrong way.** Ask which of two same-height people can be placed without the other. Let them run `tie-order`.

## Prerequisites

- Sorting with a two-part key.
- List insertion at an index.
- Why a greedy order is safe when each step only depends on what is already placed.
