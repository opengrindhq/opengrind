## Scan positions for each document

A document's score is spread over the lists, and we don't know where it sits in each one.

So look for it. Take one document and search every list. Where it turns up at some `rank`, add `1 / (k + rank)`. Where it doesn't, add nothing. Then sort the documents by score.

The picture below runs this on the fourth example, with `k = 3`. The grid on the right has a row for each document and a column for each list. Watch how many searches end in a grey zero.

<figure data-figure="search"></figure>

It is correct, because every document is checked against every list. But there are 12 searches for only 6 entries, and each search reads a list from the start.

With `d` documents and `n` entries in all, every document reads up to `n` entries. That is O(d × n) time. Two lists of the same 100,000 IDs already mean about ten billion reads. The scores take O(d) space.

## Accumulate scores and sort

An entry in a list already says everything we were searching for: which document it is, and its rank. So turn the work round. Don't take a document and look for its entries. Take an entry and add its part to its document.

Keep one score for each document, starting at 0. A hash map does this: it finds a value by its key, here a score by its ID, in about constant time. Walk the lists in order, and for each entry:

1. Work out its part, `1 / (k + rank)`.
2. Add that to the score of its document.

The picture below uses the same lists. Watch `A`. It is never first, but its two second places add up to more than one first place.

<figure data-figure="collect"></figure>

The blank cells are the searches we no longer make. A document that is missing from a list has no entry there, so it adds nothing, and no code is needed for that case.

What is left is the sort. The highest score goes first, and equal scores go in ID order.

<figure data-figure="order"></figure>

The answer is `["B", "A", "C", "D"]`. Python sorts by the pair of minus the score and the ID. The minus sign puts high scores first and leaves the IDs ascending. The other three languages compare the scores, then the IDs.

### Why it is correct

A score is a sum with one part for each list that holds the document. No ID repeats within a list, so each part belongs to exactly one entry. We read every entry once, so every part is added once.

The parts are added in the order of the lists, as the question asks. That matters because decimals in a computer are rounded, and another order can round differently.

Two mistakes are easy to make:

- **Ranks from zero.** Most loops count positions from 0, but the first rank is 1. The picture below makes this mistake on `[["y", "x"], ["w", "x"]]` with `k = 1`.
- **Sorting by score alone.** On the fourth example, Python then keeps `D` before `C`, because `D` was met first. The answer needs `C` before `D`.

<figure data-figure="ranks-from-zero"></figure>

### Cost

Each entry takes about constant work, which is O(n) in total. Sorting `d` documents adds O(d log d), so the time is O(n + d log d). The scores and the final order take O(d) space.

This method is called reciprocal rank fusion. Search systems use it to merge results from different engines, because it needs only the ranks and never compares the engines' own scores.
