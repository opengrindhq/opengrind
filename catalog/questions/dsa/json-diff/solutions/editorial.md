## Parse both, then look up shared keys

Both objects arrive as text, and the same key can sit at a different place in each. So we can't compare the strings side by side.

One way is to take each entry of `a` and scan all of `b` for the same key. That is correct. But with 20,000 entries on each side it can mean 400 million comparisons, O(n²) time. We need to find a key in `b` without scanning.

The fix is to turn each string into a table from key to value. A table like this is called a hash map. It finds a value by its key in one lookup, however many entries it holds.

### Read the entries

Keys are only letters and values are only integers. So a comma always ends an entry, and a colon always ends a key. Cut off the outer braces, split at the commas, then split each piece at its colon.

The picture below does this to both strings of the fourth example. Watch one piece become one entry of the table.

<figure data-figure="read-entries"></figure>

Two details matter here:

- The minus sign is part of the value. A reader that keeps only the digits turns `-4` into 4, and on the second example it reports nothing.
- `{}` still gives one piece, and that piece is empty. It has no colon, so skip it. Without that check, the Python code crashes on the third example.

### Compare key by key

Now walk the keys of `a` once. Look each one up in `b`, and there are three cases:

1. `b` doesn't have the key. It isn't in both objects, so leave it out.
2. `b` has it with the same value. Leave it out.
3. `b` has it with a different value. Keep it.

At the end, sort the keys that were kept. The picture below walks the same example. The arrow shows how each lookup goes straight to one entry, wherever it sits.

<figure data-figure="line-up"></figure>

### Why nothing is missed

A key in both objects is in `a`, so the walk meets it. No key repeats within an object, so it is met once and has one value to compare. A key only in `b` is never asked about, and it could never be in the answer.

"Not there" needs its own check. If a missing value counts as different from every number, then `{"a": 1}` against `{"b": 2}` returns a key, but the answer is empty.

Zero is a value too. In Python, `if other` is false both for a missing key and for 0. In the example, that mistake loses `fee`, because `b` holds 0 for it. Test for "missing" itself.

### Cost

Let `n` be the number of entries in the larger object. Reading the strings takes O(n) time, because each entry is at most a few characters long. The walk does one lookup per key, each constant time on average. Sorting up to `n` keys takes O(n log n), so that is the total.

The C++ version uses a map that keeps its keys in order. Each insert and lookup there costs O(log n), but the keys come out sorted, so the total is the same.

The two tables take O(n) space.
