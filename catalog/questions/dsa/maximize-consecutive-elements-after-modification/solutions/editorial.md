## Walk the sorted values with a best-run table

Each element has a choice, and the right choice depends on elements you haven't looked at yet. A 5 might be needed as a 5, or as a 6.

The simplest way is to try everything. Each element can stay or rise, so `n` elements give 2ⁿ changed arrays. Even 40 elements make about a trillion. We need a way to decide late.

Sort first. Then the elements of any run can be added from the smallest value up. An element with a larger starting value never ends below one with a smaller starting value.

Now think of a run that ends at 6. To grow it, we need an element that ends at 7. It doesn't matter which elements made the run, only that it ends at 6 and how long it is. **So for each final value, keep one number: the longest run so far that ends there.** We call it `best`.

An element with value `v` can add to that in two ways:

- **It stays at `v`.** It extends the longest run ending at `v - 1`, so the new length is `best[v - 1] + 1`.
- **It rises to `v + 1`.** It extends the longest run ending at `v`, so the new length is `best[v] + 1`.

We store both, each only if it beats the number already there. Nothing has to be decided yet.

The picture below walks the third example, `nums = [5, 5, 8, 7]`. Watch the second 5: it rises onto the run that the first 5 made. Then watch the 8 replace an old 1 with a 4.

<figure data-figure="best-ending"></figure>

The answer is the largest number stored, 4. One 5 stays, the other becomes 6, and the 7 and 8 stay. It isn't the last number stored: the 9 ends a run of only 2.

Keeping the best answer for each smaller question, and building the next from those, is called dynamic programming.

### Why nothing is missed

Take the best run there is, and add its elements in sorted order. Each one ends exactly one above the element before it. When we reach an element, the run below it is already counted in `best`, or a longer one is. So the number we store is never too small. It is never too big either, because each number counts a run we could really pick.

### The traps

**Merging equal values.** Two 5s can end as 5 and 6, so they are not one element. The picture below drops the repeat and walks the same example. It finds 3, not 4.

<figure data-figure="merged"></figure>

**Using one element twice.** Read `best[v]` before you write it. If the element first stays and updates `best[v]`, then rising would extend a run that already holds it. On `nums = [7]` that mistake gives 2, but the answer is 1.

**Skipping the sort.** In the order given, 8 comes before 7. When the 8 is placed, no run ends at 7 yet. The answer comes out as 3, not 4.

### Cost

Sorting takes O(n log n) time. The walk does a few lookups for each element, so sorting decides the total.

Each element writes at most two numbers, so a hash map needs O(n) space. The C++, Java and JavaScript code uses an array with a slot for every value up to the largest plus one. With values up to a million, that can be about a million slots, however short `nums` is.
