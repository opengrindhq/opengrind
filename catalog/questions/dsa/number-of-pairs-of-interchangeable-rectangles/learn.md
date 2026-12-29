## Pattern

Give items that should match the same key, then count each key in one pass.

## Key insight

Divide a width and height by the largest number that divides both, and equal ratios become the same two numbers. So each rectangle adds as many pairs as there are earlier rectangles with its two numbers. One count for each key gives that without looking back.

## Questions that lead there

1. Show `question`. Which rectangles have equal ratios, and how many pairs is that?
2. How can you tell that 4 ÷ 6 equals 2 ÷ 3 without dividing?
3. How would you count the pairs with no cleverness at all? Show `compare-all`, then step through it.
4. How many cells of the grid does one comparison settle? How many cells are there for 100,000 rectangles?
5. Show `same-cut` up to the five sizes. Which ones have the same shape?
6. What must be true of a square's side if equal squares fill the rectangle exactly? Show the cuts.
7. Count the squares across and down. What do you notice? Show the counts.
8. Once equal ratios look the same, what do you need to know about the earlier rectangles: where they are, or how many?
9. Show `count-shapes`, then step through it. When a rectangle's numbers have no count yet, which cells does that rule out?
10. The "same before" line holds what each rectangle added. What do those numbers add up to, and why?
11. How large can the total get when every rectangle has the same ratio?

## Traps

- **Using the width and height as they are.** Ask: "Do 2 by 4 and 1 by 2 get the same key?" Let them run `scaled-copies`.
- **Dividing whole numbers.** Ask: "What is 2 divided by 3 when the fraction is dropped?" Let them run `example-1`.
- **Ignoring which side is the width.** Ask: "Is 3 by 1 the same ratio as 1 by 3?" Let them run `order-matters`.
- **Raising the count first.** Ask: "Can a rectangle pair with itself?" Let them run `single-rectangle`.
- **A total that is too small to hold the answer.** Ask how many pairs 100,000 equal squares make. In a language with 32-bit integers, let them run `all-squares`.

## Prerequisites

- Lists, and a single pass over them.
- Reading and changing a count in a dictionary.
- What it means for one number to divide another. Euclid's algorithm can be taught on the way.
