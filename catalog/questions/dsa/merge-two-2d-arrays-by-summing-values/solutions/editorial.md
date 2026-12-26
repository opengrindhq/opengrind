## Search the other list for each id

An id may be in one list or in both. Before we write its value, we need to know whether the other list has it too.

The simplest way is to look. Take each pair of `nums1` and search all of `nums2` for the same id, adding the value if it is there. Then go through `nums2` for the ids that `nums1` lacks.

The picture below runs this on the first example. Watch the order of the result.

<figure data-figure="scan"></figure>

It is correct, because every id is looked for in the whole other list. But it starts a new search for each pair, and still has to sort at the end.

With `n` pairs in one list and `m` in the other, the searching takes O(n × m) time. Sorting the result adds O((n + m) log(n + m)). The result holds at most n + m pairs, so the space is O(n + m).

With 200 pairs in each list, that is at most 80,000 comparisons, which passes here. It just does far more work than needed.

## Write each pair once, in order

Both lists arrive sorted by id, and the search never used that.

Call the first pair not yet written in a list its **front**. The first example starts with fronts 1 and 2. Could `nums2` still hold a 1? No. It is already at 2, and its ids only go up.

**The smaller front id has no match left in the other list, and no waiting id is smaller. So its pair is the next one in the result, and we can write it now.**

Keep an index at each front, `i` for `nums1` and `j` for `nums2`. Each step compares the two front ids:

1. **They differ.** Write the pair with the smaller id, and move that index. The other one stays.
2. **They are equal.** Write the id once with the sum of the two values, and move both indexes.

When one list runs out, copy the leftover pairs of the other. In the picture below, orange shows why each smaller front is safe to write.

<figure data-figure="walk"></figure>

Moving one index through each sorted list like this is called two pointers. Joining sorted lists this way is a merge.

### Why it is correct

Each step writes the smallest id still waiting, so the result comes out sorted. Two pairs with the same id always meet. Whichever index reaches that id first waits there, because the other front is still smaller and goes first.

The leftover pairs are safe to copy too. They are already in order, and their ids are larger than every id written.

### Three traps

**Moving only one index on a shared id.** The other index still points at that id, so it is written again. The picture below shows it on the first example, and the test `one-id-shared` catches it too.

<figure data-figure="written-twice"></figure>

**Stopping when one list runs out.** In the test `first-only-tail`, `nums1` still holds `[9, 9]` when `nums2` is finished. Without the copy, that pair is lost.

**Keeping only shared ids.** In the test `disjoint-blocks`, the lists share no id. All six pairs belong in the result, not an empty list.

### Cost

Every pair is written or added once, and no index goes back. That is O(n + m) time: at most 400 pairs here, and no sort. The result takes O(n + m) space. Beyond it, we keep only the two indexes and the current pairs.
