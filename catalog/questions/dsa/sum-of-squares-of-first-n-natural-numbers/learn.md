## Pattern

A closed form: one expression that gives a whole sum, with no loop. Draw the sum as a shape, then fit copies of the shape together so that every box adds up to the same number.

## Key insight

Make a row of `i` boxes for each `i`, with `i` in every box. The rows make a triangle, and its total is the answer. Turn the triangle three ways, and the three numbers in any box always add up to `2n + 1`. So the answer is the number of boxes, times `2n + 1`, divided by 3.

## Questions that lead there

1. Show `question`. What are the totals for `n = 1`, `n = 2` and `n = 3`?
2. How can you get 3 × 3 using only addition?
3. Show `row-by-row`, then step through it. Before each row, ask what the total will be.
4. How many additions does the loop take for `n = 500000`? What if it added `i * i` in one go?
5. Show the first triangle of `turned-triangles`. Why is it awkward to add?
6. Show the two turned triangles. Why do all three have the same total?
7. Step to the top box, then one box down, then one box right. Which number goes up, and which goes down?
8. Why must every other box have the same sum?
9. Show `by-formula`, then step through it. How does the upside-down copy count the boxes?
10. Where does the 6 in the code come from?
11. Show `half-row`. What is half of 3 in whole numbers, and which boxes did the code lose?
12. How large is the product for `n = 500000`, and what type holds it?

## Traps

- **Halving n first.** An odd n has no whole half, so half a row of boxes is lost. Let them run `odd-trap`, where it gives 9, not 14.
- **A 32-bit total.** Ask how large the answer gets for n = 2000. Let them run `overflow-trap`, where a 32-bit total comes out negative.
- **A 32-bit product.** The product is 6 times the answer, so it overflows first. Making only the result 64-bit is too late. Let them run `overflow-trap` again.
- **Missing the last square.** A loop that stops early leaves out n squared. Let them run `example-3`, where it gives 0, not 1.

## Prerequisites

- Loops, and a loop inside a loop.
- Whole-number division, and how large a 32-bit integer can get.
