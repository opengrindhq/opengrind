## Check every element to the right

An element can be greater than its neighbour and still not be a leader, because a larger one may sit far down the array. So looking next door is not enough.

The simplest way is to look at all of them. For each element, go through the elements to its right in order. Stop at the first one that is at least as large, because it rules the element out. If there is none, keep the element.

The picture below does this on the fourth example. Its grid has a cell for every pair of positions, and each step fills one row.

<figure data-figure="check-each"></figure>

This is correct, because an element is kept only after everything to its right turned out smaller.

But look at row 2. A leader has to look all the way to the end. If the values fall from left to right, every element does that. That is about n²/2 comparisons, and close to 2 billion within these limits. So this is O(n²) time, which is too slow. The list of leaders takes up to O(n) space.

## Scan from the right, keeping the largest so far

**An element greater than the largest one to its right is greater than all of them. One that isn't is ruled out by that largest one.** So each element needs a single comparison.

How do we know the largest value to the right? Walk from the last element to the first, and remember the largest value passed so far. This remembered value is called a running maximum.

The last element has nothing to its right, so it is always a leader, and it is the first value to beat. At each element after that, compare it with the remembered value. If it is greater, collect it and remember it instead. If not, move on.

In the picture below, the shading reaches the value to beat. Watch for the elements that rise above it.

<figure data-figure="one-level"></figure>

We walk from right to left, so the leaders come out in reverse. Reverse the list at the end.

### Why nothing is missed

When we reach an element, we have passed everything to its right and nothing else. So the remembered value is exactly the one it has to beat.

Four slips break this:

- **Looking only at the next element.** On `[5, 2, 9, 1]`, 5 is greater than 2, but 9 rules it out. The answer is `[9, 1]`.
- **Counting a tie.** Writing `>=` in place of `>` keeps both 4s of `[4, 4, 2]`. Only the second one is a leader.
- **Starting the remembered value at 0.** On `[-3, -8, -1, -5]` nothing is above 0, so nothing is collected. The answer is `[-1, -5]`. Start with no value at all, and let the last element set it.
- **Forgetting to reverse.** On `[9, 7, 5, 3]` the walk collects 3, 5, 7, 9. The answer is `[9, 7, 5, 3]`.

### Cost

Each element is visited once and compared at most once, and reversing the list takes at most `n` more steps. So this is O(n) time. The list of leaders can hold every element, so it is O(n) space. Besides that list, we keep only the remembered value and the current position.
