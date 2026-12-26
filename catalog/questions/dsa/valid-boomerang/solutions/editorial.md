## Compare the two steps from the first point

Three points can bend at any angle, or not at all. We need a test that tells a straight line from every bend, however slight.

The first idea is to compare slopes. Work out up divided by across from the first point to each of the others. Equal slopes mean one line. But a vertical line has zero across, and dividing by zero fails. Whole-number division fails too: 1/3 and 2/5 both become 0. So we want the same comparison without the division.

Stand on the first point and take a step to each of the other two. Each step has two numbers: how far across, and how far up. On one line, one step is the other one stretched, so across and up grow by the same factor. Multiply the across of each step by the up of the other. Each product then carries that factor once, so the two products are equal.

The picture below runs this on three points of a line. Watch the two rectangles: they have different shapes but the same area.

<figure data-figure="one-line"></figure>

Now the first example, where the points bend. Watch how across grows from one step to the other while up shrinks.

<figure data-figure="a-bend"></figure>

The code subtracts to get the two steps, multiplies twice, and returns true when the products differ. The difference between these two products is called the cross product. It is zero exactly when the products match.

### Why it's correct

We have seen that points on one line give equal products. It works the other way too. If neither step is zero and the products match, then across and up are in the same proportion in both steps. So both steps run along one line through the first point.

Two equal points need no check of their own. If the second or third point equals the first, its step is zero both ways, so both products are 0. If the second equals the third, the two steps are the same, and so are the products. Either way they match, and the answer is false.

A vertical line needs no special case either. The picture below runs the second example, where a slope would divide by zero.

<figure data-figure="straight-up"></figure>

Checking only that the points are different is not enough. On `[[1, 1], [2, 3], [4, 7]]`, the points of the first picture, all three differ, so that check returns true. They are on one line, so the answer is false.

### Cost

There are always three points, so the work is four subtractions, two multiplications and one comparison. That is O(1) time. Only a few numbers are kept, so it is O(1) space.
