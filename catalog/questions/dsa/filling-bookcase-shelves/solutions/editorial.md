## Try every last shelf

The books can't be reordered, so the only choice is where each shelf ends. The hard part is that a shelf can fit another book and still be better without it.

Packing each shelf until nothing more fits is the first idea most people have. The picture below runs it on the fourth example, where a shelf is 5 wide. Watch where book 1, the tallest, ends up.

<figure data-figure="fill-up"></figure>

Book 1 fits beside book 0, so it goes there. The other two books then need a shelf of their own, and the total is 14. Leaving book 0 alone gives 11.

We could try every way to split the row instead. Each gap between two books either ends a shelf or doesn't. So `n` books have up to 2ⁿ⁻¹ splits, far too many for 1,000 books. Most of that work is repeated: many splits end with the same last shelf, and each one arranges the books in front of it again.

So ask only about the last shelf. It ends with the last book, and we choose which book it starts with. The books in front of it are the same question with fewer books. Their lowest height doesn't depend on what the last shelf holds, so work it out once and keep it.

Let `best[i]` be the lowest total height for the first `i` books. For each last shelf that fits:

`total = best[start] + tallest`

Here `start` is the shelf's first book, and `tallest` is the height of its tallest book. Keep the smallest total in `best[i]`. Building each answer from smaller answers already kept is called dynamic programming.

In the picture below, the blue books share the last shelf. The orange books are in front of it, and the orange box holds their lowest height. The arrow adds the last shelf's height to that. Watch box 4. Its last shelf grows one book at a time, and the total falls from 16 to 14 to 11.

<figure data-figure="last-shelf"></figure>

### Why nothing is missed

Every arrangement has some last shelf, and we try each one that fits. The books in front of it should be as low as possible, and their box already holds that.

We stop when the shelf is too thick, because starting even earlier only adds thickness. Stopping at a taller book is a mistake. The shelf grows, but that book leaves the shelves in front, which may get lower by more. With `books = [[1, 5], [1, 1]]` and a width of 2, that mistake returns 6, but the answer is 5.

### Cost

For each of the `n` books, the last shelf may reach back over all the books before it. That is O(n²) time. The width and the tallest book are carried along, so each step back is constant work. The boxes take O(n) space.
