## Swap the two positions

The swap itself is easy. The care goes into where the two elements are, because positions count from 1 and indexes count from 0.

The simplest way needs no formula. Walk from the first element and count to `K`. Then walk back from the last element and count to `K` again. Swap the two values you stopped on. That is correct, but each walk can pass almost every element. For 5,000 elements that is up to about 10,000 steps, or O(n) time. It is still fast at this size, so what we save here is small.

An array doesn't need the walk. Given an index, it goes straight to that element. So we only need the two indexes.

An index says how many elements stand before that one. So count what stands before each of our two elements. The picture below does this for the second example. Watch the braces: each one covers the elements being counted.

<figure data-figure="two-positions"></figure>

Before the element `K` places from the start there are `K - 1` others. Its index is `K - 1`.

The element `K` places from the end is the first of the last `K` elements. The other `N - K` all stand before it. Its index is `N - K`.

### Why it is right for every K

Nothing in that count depended on the values, or on which half of the array `K` falls in. The next picture tries every allowed `K` on the same array. Watch the two colours walk toward each other, meet and pass.

<figure data-figure="every-k"></figure>

- **They can meet.** When `N` is odd and `K` is the middle position, both indexes are the same. The element is swapped with itself, and the array doesn't change.
- **They can pass.** For a large `K`, the element counted from the start stands to the right of the other one. The swap is the same in either order.
- **They stay inside.** `K` is at least 1 and less than `N`, so both indexes are between 0 and `N - 1`.

Equal values need no care either. We swap by index and never search for a value.

### Two slips

The first is using `K` itself as an index. The picture below shows it on the first example.

<figure data-figure="zero-based"></figure>

Both elements picked are one place too far in. On `[8, 1, 2, 3, 9]` with `K = 1`, this gives `[8, 3, 2, 1, 9]`. The answer is `[9, 1, 2, 3, 8]`.

The second is losing a value. After `arr[start] = arr[end]`, the old value at `start` is gone. Save it in a third variable first, as the Java solution does. The other languages have a swap that does this for you.

### Cost

Two subtractions and one swap take the same time for any array length, so the time is O(1). The swap happens in the array we were given, with only a few extra variables, so the space is O(1).
