## Search every jug state

The jugs have no markings. The only amounts we can be sure of are the ones the moves leave behind, and it isn't obvious which those are.

The simplest way is to try everything. A **state** is the pair of levels in the two jugs. From any state there are six moves: fill either jug, empty either jug, or pour either one into the other.

Start with both jugs empty. Keep new states in a queue, a waiting line where the oldest leaves first. Take one off, check its total, and add every new state its moves reach. This is breadth-first search.

The picture below runs it on `x = 4`, `y = 6`, `target = 7`. Watch the border of the grid.

<figure data-figure="every-pair"></figure>

No box inside the border is ever reached, because every move leaves some jug empty or full. The border has `2(x + y)` boxes, so the search takes O(x + y) time and O(x + y) space.

It is correct, and fast enough here. But look at the totals it met: 2, 4, 6, 8 and 10. The search doesn't say why 7 is missing.

## Follow one routine through every total

Pouring never changes the total. Only filling and emptying do. So we can stop searching and follow one fixed routine:

1. If jug x is empty, fill it. Otherwise empty jug y.
2. Pour jug x into jug y.

If water is left in jug x after a pour, jug y must be full. So each pass either adds exactly `x` or removes exactly `y`.

Watch the row of totals below. Each arrow is one pass.

<figure data-figure="all-totals"></figure>

### Why the routine misses nothing

Let `g` be the largest number that divides both `x` and `y`. Every move leaves each jug's level a multiple of `g`. So the total is a multiple of `g` too, and other totals can never happen.

Now the other direction. Put the totals on a circle of `x + y` marks. Going back `y` lands on the same mark as going forward `x`, so every pass goes `x` forward. Steps of `x` around that circle visit every multiple of `g` before they repeat one. The mark for 0 is also the mark for `x + y`, so the walk ends with both jugs full.

The multiples of `g` are therefore exactly the totals we can reach. With jugs of 3 and 5, `g` is 1, and the routine meets 3, 6, 1, 4, 7, 2, 5, 8: every total.

There are at most `x + y` passes, so this is O(x + y) time. It stores a few numbers, so it is O(1) space.

## Check the common factor and the total

We know which totals can happen, so there is no need to pour at all. The answer is `true` when both of these hold:

- `target` is at most `x + y`, the most the jugs can hold.
- `target` is a multiple of `g`.

What is left is finding `g`. Cut the longer length by the shorter one. Any number that divides both also divides the part left over. It works backwards too, so the smaller pair has the same `g`. Repeat until nothing is left over. This is Euclid's algorithm, and `g` is the **greatest common divisor**, or gcd.

The picture below finds the spacing of 4 and 6, then cuts the target with it.

<figure data-figure="spacing"></figure>

That the gcd is a mix of `x`s added and `y`s removed is known as Bézout's identity.

### Two checks, not one

Each check catches what the other lets through. With jugs of 4 and 6, a target of 5 fits, but it isn't a multiple of 2. With jugs of 2 and 4, a target of 8 is a multiple of 2, but the jugs hold only 6.

The limit is `x + y`, not the larger jug. Two jugs of 1 can hold 2 together.

### Cost

Once the longer length is on top, every two passes at least halve it. So the time is O(log(min(x, y))), and the space is O(1).
