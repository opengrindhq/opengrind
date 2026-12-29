## Pattern

Counting with dynamic programming. Fix one choice that every answer must make, split what is left into two smaller counts, multiply them, and add over every choice.

## Key insight

The rope of point 0 closes off two sides, and no other rope can go from one to the other. So the two sides are counted separately and their counts multiply. Only the number of points on a side matters, so the same few counts are used again and again.

## Questions that lead there

1. Show `question`. Why do two of these count, and what is wrong with the third?
2. Could you list every pairing for 20 points? How many would there be?
3. Point 0 is tied to someone in every pairing. If it is tied to 3, can a rope go from 1 to 4? Let them answer, then show `sides` up to the two closed sides.
4. Can point 0 be tied to 2? Now show the impossible partner.
5. So which partners are left for point 0 when there are 6 points?
6. Does it matter which points are on a side, or only how many?
7. Take ten points with 0 tied to 5. Each side has 2 ways. How many pairings is that? Let them answer, then show `multiply`.
8. How many ways are there to pair up no points at all?
9. Which counts must be ready before you can do 6 points? Show `fill`, then step through it.
10. Can one pairing be counted under two partners of point 0?

## Traps

- **Starting the empty side at 0.** Every product becomes 0. Ask: "How many ways are there to tie nothing?" Let them run `example-1`.
- **Adding the two sides.** Ask: "Can each blue way go with each orange way?" Let them run `example-1`.
- **Forgetting the rope of point 0 itself.** The other side has the total, minus one, minus the ropes on the first side. Without the minus one, the code reads a box that isn't filled yet. Ask: "With 3 ropes and 1 on the blue side, how many are on the orange side?" Let them run `example-1`.
- **Letting point 0 take any partner.** Counting a lone point as one way gives 3 instead of 2. Ask: "Who does the lone point pair with?" Let them run `example-1`.
- **Dividing after the remainder.** Ask: "Does the remainder still divide evenly by the number of ropes plus one?" Let them run `mod-division-trap`.
- **Leaving out the remainder.** The answer is right until the count passes 1000000007. Let them run `forty-points`.

## Prerequisites

- Multiplying counts for choices that don't affect each other, and adding them for choices that can't happen together.
- Filling a list from small sizes to large, where each entry uses earlier ones.
- Taking a remainder after each addition and multiplication.
