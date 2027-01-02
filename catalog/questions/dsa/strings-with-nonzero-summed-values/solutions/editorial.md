## Add up each string, then keep the nonzero totals

One string's total is easy: add up its integers. The hard part is that the pairs of every string are mixed together.

The simplest way is to take the strings one at a time. For each different string, read all the pairs and add up only its own integers. This is correct, but every string costs a full read. With 100,000 pairs that all have different strings, that is 10 billion reads, or O(n²) time.

Most of those reads are wasted. While adding up `apple`, we read the integers of `pear` and ignore them.

But each pair already names the string it belongs to. So add its integer to that string's total right then. One read of the pairs fills every total.

A hash map holds the totals. It stores a number under a key, here the string, and finds it again without a search. A new string counts from 0, so its first integer becomes its total.

The picture below runs this on the first example. Watch `pear`, whose total reaches zero halfway through.

<figure data-figure="add-up"></figure>

Now each string has one final total. Go through them, keep each string whose total is not zero, and sort what was kept.

<figure data-figure="keep"></figure>

### Why it's correct

Every integer is added exactly once, to the total of its own string. So after the last pair, each total is the full sum for that string. A string has only one total, so it can't be returned twice.

The check must wait for the last pair. On `partial-zero-trap`, the string `q` comes with 2, -2 and 5. Its total is 0 after two pairs, but it ends at 5. Dropping `q` for good at the first zero would lose it.

The check must also be "not zero", and not "above zero". The picture below shows the second one on `negative-only`.

<figure data-figure="only-positive"></figure>

Three more things can go wrong:

- **A zero among the integers.** On `zero-value-nonzero-total`, the string `r` comes with 0 and 3. Its total is 3, so it stays.
- **The order.** A map does not give its strings in sorted order. Sort the kept strings at the end.
- **The size of a total.** It can reach 10¹⁴, far past a 32-bit integer. In 32 bits, a total of 4,294,967,296 would wrap round to exactly 0, and its string would be lost. So the C++ and Java totals are 64-bit.

### Cost

Adding takes one lookup and one write for each pair, which is O(n) time on average. Sorting the kept strings takes O(n log n) at worst, when nearly every string is different. So the whole answer is O(n log n). Strings have at most 10 characters, so comparing two counts as constant work.

The map holds at most one total for each pair, so the space is O(n).
