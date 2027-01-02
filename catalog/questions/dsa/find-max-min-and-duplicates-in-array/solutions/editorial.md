## Compare every pair

The greatest and smallest are easy: read each value once and keep the best so far. The repeats are harder, because the two copies of a value can sit anywhere in the list.

The simplest way is to compare every pair. Take each value in turn and look for another copy among the values after it. If one turns up, add the value to the answer, unless it is there already.

The picture below walks the first example, `nums = [4, 1, 7, 4, 9, 1, 3]`. The grid has a cell for every pair of positions. Each step fills one row.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But most rows find nothing, and they still cost one check for every cell. With 100,000 values there are about 5 billion pairs. That is O(n²) time. The only extra list is the answer itself.

## Single pass with counts

To know whether a value repeats, we don't need to find its other copy. We only need to remember how many copies have come by.

So keep a count for each different value. Reading a value adds one to its count, and a count above 1 means a repeat. The greatest and smallest fit in the same pass.

The picture below runs this on the same list. Watch the second 4 and the second 1. Each finds its count waiting, so there is no search back through the list.

<figure data-figure="count-pass"></figure>

A structure that stores something under each value and finds it again quickly is called a hash map. One that holds counts is often called a frequency map.

Now the counts hold every repeat. Go through them, keep each value counted more than once, and put those values in ascending order.

<figure data-figure="gather"></figure>

The Python and JavaScript code gathers first, then sorts. The C++ and Java code uses a map that keeps its values in order, so the repeats come out in ascending order with no sort at the end.

### Why it is correct

Every copy of a value adds to the same count. So a count ends above 1 exactly when the value appears more than once. Each different value has one count, so it is listed at most once, even if it appears five times.

Start the greatest and smallest at the first value, not at 0. On `nums = [-5, -20, -5, -8]`, a greatest that starts at 0 stays at 0, which isn't in the list. The answer is -5.

In JavaScript, a plain `sort()` compares numbers as text and puts 27 before 3. Pass it a function that subtracts the two numbers.

### Cost

- **Time:** O(n log n) in the worst case. In Python and JavaScript, the pass takes O(n) on average, and sorting the repeated values adds the rest. There can be up to `n / 2` of them. In C++ and Java, each update of the ordered map takes O(log n).
- **Space:** O(n), since every value may be different and need its own count.
