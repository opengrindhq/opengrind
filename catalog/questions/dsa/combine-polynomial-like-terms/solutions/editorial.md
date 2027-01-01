## Search the combined list for each term

Adding two coefficients is easy. The hard part is knowing whether a term's degree has come before, and where its total is.

The simplest way is to look. Start with an empty combined list and take the terms one at a time. Read the list from the start. If an entry has the same degree, add the coefficient to it. If none has, start a new entry at the end. When all terms are in, put the highest degree first and leave out any total of zero.

The picture below runs this on the fourth example, `coefficients = [4, 3, -7, 6, -3, 8]` and `degrees = [1, 5, 0, 1, 5, 2]`. Watch the grid, which has a column for each term. Each cross is an entry that was read and had another degree.

<figure data-figure="search"></figure>

It is correct, because a new entry starts only after every entry has been read. But a new degree always costs a full read, and the list keeps growing. With 100,000 different degrees, that is about 5 billion reads. This is O(n²) time, and O(n) space for the list.

We need to reach the right total without reading the others.

## Total each degree, then list

The degree itself says where a coefficient belongs. So keep one running total for each degree, stored under that degree.

A hash map does this. It stores values under a key, here the degree, and finds a key without reading the others. For each term:

1. Look up the total for its degree. If there is none, use 0.
2. Add the coefficient and store the new total.

The picture below runs this on the same terms. Watch degrees 1 and 5 when they come a second time. Their totals are found at once.

<figure data-figure="add-up"></figure>

The totals are right, but they are in the order the degrees first came. So sort the degrees from highest to lowest and write out each one's total. The picture below does this. Watch degree 5, whose two terms cancelled.

<figure data-figure="write-out"></figure>

The C++ and Java code use a map that keeps its keys in order. They need no separate sort: walking the map backwards goes from highest to lowest.

### Why it's correct

Every coefficient is added exactly once, to the total of its own degree. Each degree has one total, so it appears at most once in the answer.

The trap is writing out every degree that came. On `coefficients = [3, -3, 2]` and `degrees = [2, 2, 0]`, that returns an extra `[0, 2]`. The right answer is only `[2, 0]`. Check the total, and check it at the end, when no later term can change it.

Another slip is in the size of the sum. If 100,000 terms of 100,000 share a degree, the total is 10 billion. That does not fit in 32 bits, so the C++ and Java totals are 64-bit.

### Cost

Adding the coefficients takes one lookup and one write for each term. That part is O(n) time on average. Sorting the degrees takes O(n log n), so the whole answer does too. The ordered map costs the same: each of its lookups takes O(log n).

There is at most one total for each term, so the space is O(n).
