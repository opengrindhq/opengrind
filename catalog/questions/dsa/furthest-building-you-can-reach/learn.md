## Pattern

A greedy walk with a min-heap: pay for each climb as you meet it, and change an earlier choice when a bigger climb arrives.

## Key insight

A ladder saves the most bricks on the biggest climb. So when there is one climb too many for the ladders, pay for the smallest of them with bricks, the new one included. The others keep their ladders.

## Questions that lead there

1. Show `question`. Which steps cost something, and what are your two ways to pay?
2. Two ways reach the same building with the same number of ladders used. Which one would you keep?
3. So what is worth writing down for each building? Show `every-count`, then step through it.
4. How much work is that for 100,000 buildings and 100,000 ladders?
5. What if you use the ladders first and the bricks after? Show `ladders-early`, then step through it. Which ladder was wasted?
6. If you could see every climb first, which ones would get the ladders?
7. You can't see them first. A climb arrives and every ladder is in use. Which one climb is the cheapest to pay with bricks?
8. Show `smallest-gives-up`, then step through it. When does the new climb pay for itself, and when does an earlier one?
9. The bricks run out. How do you know no other way of paying gets further?
10. What has to hand you the smallest climb quickly, again and again?

## Traps

- **Ladders on the first climbs.** Ask: "Which climb saves you the most bricks?" Let them run `ladder-on-largest-trap`.
- **Bricks whenever they cover the climb.** Ask: "What if the first climb is big and the later ones are small?" Let them run `bricks-first-trap`.
- **Counting a step down.** Ask: "What does going down cost, and what would your code do with a negative climb?" Let them run `fall-then-climb`.
- **Always giving the new climb the ladder.** The new climb may be the smallest. Ask what happens to the climb of 2 in `example-4`, then let them run `bricks-first-trap`.
- **Returning the wrong building.** When a climb can't be paid, the answer is the building it starts from. Let them run `example-2`.

## Prerequisites

- Walking an array once while keeping a running total.
- A min-heap, at least as a box that hands back its smallest item.
- Saying why a greedy choice is safe, at least informally.
