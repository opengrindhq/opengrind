## Count the larger values for each position

An element is kept or left out because of its value, but the answer is a list of positions. And copies of one value must not be counted as several.

Start with one position. Its value is among the `k` largest when fewer than `k` different values are larger than it. So collect those larger values in a set, which holds each value once, and compare its size with `k`.

The picture below does this for the first example, with `k = 2`. Each step takes one position. Watch the row named `larger`: the value 5 appears twice in the array, but only once there.

<figure data-figure="count-larger"></figure>

This is correct, but every position looks at the whole array again. For 10,000 elements that is 100 million comparisons, so the time is O(n²). The set can hold up to n values, so the space is O(n).

Much of that work is repeated. Two positions with the same value always get the same answer, yet we work it out twice.

## Top values, then one scan

Equal elements are all kept or all left out. So the choice is about values, and it needs to be made only once: find the `k` largest different values, then collect every position that holds one.

Sorting the array looks like a quick way to find them. It goes wrong if the copies stay in. The picture below tries it on `arr = [8, 3, 8, 8, 1, 3]` with `k = 2`.

<figure data-figure="copies"></figure>

Two copies of 8 used up both places, and the value 3 was missed. So remove the copies first, and only then sort. The next picture shows the three steps on the first example.

<figure data-figure="choose"></figure>

Once the different values are in order, a value's place tells how many are larger. The first has none, the second has one, and so on. The first `k` places hold exactly the values with fewer than `k` larger ones. That is the same test as before, done for all values in one sort.

Now go back to the array. Put the chosen values in a set called `top`, a collection that answers "is this value here?" in about constant time. Then look up each element once.

<figure data-figure="scan"></figure>

### Why nothing is missed

Every element is looked up, and its value alone decides. All copies of a chosen value are kept, and no copy of any other value is. The scan goes from left to right, so the positions come out in increasing order without another sort.

The copies are the trap. On the array with three 8s, sorting with the copies left in returns `[0, 2, 3]`. The right answer is `[0, 1, 2, 3, 5]`, because 3 is the second largest value.

### Cost

Removing the copies takes O(n) time. Sorting at most n different values takes O(n log n), and the scan takes O(n). So the total is O(n log n) time. The set, the sorted values and the answer take O(n) space.

When `k` is small, the full sort does more than we need. A heap that holds only the best `k` values finds them in O(n log k) time. For 10,000 elements the sort is already fast, and it is simpler to write.
