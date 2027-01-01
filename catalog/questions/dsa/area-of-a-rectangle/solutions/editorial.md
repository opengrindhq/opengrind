## Count every unit square

The formula is in the question, so the code is one line. What needs a closer look is why the two sides are multiplied, and not added.

Area is the space inside a shape. We measure it in unit squares, which are squares with sides of 1. So the most direct way is to cut the rectangle into unit squares and count them.

There is one row of squares for each unit of `length`. Each row holds one square for each unit of `breadth`. Two loops visit them all: the outer loop picks a row, and the inner loop adds 1 for each square in it.

The picture below runs this on the first example. Each step counts one row. Watch how much the area grows each time.

<figure data-figure="count-squares"></figure>

Every square is counted once, so the answer is correct. The cost is the number of squares: O(length × breadth) time and O(1) space. At the largest input that is 100 × 100 = 10,000 additions. That is fast enough to pass, but almost all of it is repeated work.

## Multiply the sides

Every row added the same amount. All the rows are equally wide, so once we know one row, we know them all. Adding the same number again and again is multiplication.

The picture below finds the two counts we need, and then puts them together.

<figure data-figure="equal-rows"></figure>

So the area is `length * breadth`, with no loop.

### Why it is always right

A rectangle has `length` rows, and each row has exactly `breadth` squares. None of them overlap and nothing is left over. Turning the rectangle on its side swaps the two numbers, and the product stays the same.

A side of 0 needs no special case. There are no rows, or the rows are empty, and a product with 0 is 0.

### The trap: adding the sides

Adding also uses both numbers, so it can feel right. But the sum of the four sides is the length of the edge. The picture below shows both on the first example.

<figure data-figure="edge-or-inside"></figure>

The same mistake can hide in a shortcut for squares, where someone returns side plus side. With sides of 2 it even looks right, because 2 + 2 and 2 × 2 are both 4. The test `one-by-one` catches it: 1 + 1 = 2, but the area is 1.

### Cost

The code does one multiplication, whatever the input. That is O(1) time and O(1) space. The largest answer here is 10,000, so it fits easily in a 32-bit integer.
