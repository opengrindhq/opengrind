## Count the ones in each index

Each value comes with its index, and only the index decides whether the value counts. It is easy to start looking at the values instead.

The direct way does what the question says. Write each index in binary, look at every digit, and count the ones. If the count is exactly `k`, add the value at that index.

An index here is at most 999, so it has at most 10 binary digits. With 1,000 values, that is at most 10,000 looks. This is already fast, so there is nothing to speed up. What matters is to check the right number, with the right test.

The picture below runs this on the second example. Every value is 6, so the values can't tell you which to add. Watch the `ones in index` column: a value is added only when its index has 2 ones.

<figure data-figure="check-each"></figure>

### Counting the ones

Most languages can count the ones for you. The name to search for is popcount, short for population count. The Python code writes the index in binary as text and counts the `"1"` characters. C++ and Java have a built-in for it.

The JavaScript code counts with a short loop, `x &= x - 1`. It clears the lowest one each time round. The picture below follows it on index 12, from a longer list.

<figure data-figure="clear-lowest"></figure>

The loop goes round once for each one and skips the zeros. For index 0 it never starts, so the count is 0.

### Why it's correct

The loop reaches every index once, so no value is missed or added twice. Each count is the true number of ones in that index. So a value is added exactly when the question says it should be.

### Easy mistakes

The question says exactly `k`, which is easy to read as "at least `k`". The picture below runs that mistake on `[2, 3, 4, 5]` with `k = 1`.

<figure data-figure="at-least-k"></figure>

The mistake shows only once an index has more ones than `k`. Index 3 is the first with two ones, so a shorter list would hide it.

Two more slips are common:

- **Counting the ones of the value.** In the second example every value is 6, which is `110` in binary and has two ones. This slip adds all six values and returns 36. The answer is 12.
- **Starting at index 1.** Index 0 has no ones, so it counts when `k` is 0. It is the only index that does. Skip it on `[42]` with `k = 0`, and you return 0 instead of 42.

`k` can also be larger than any count. Ten ones need an index of at least 1,023, and the last index here is 999. So for `k = 10` nothing is added, and the total stays 0. No special case is needed.

### Cost

Let `n` be the length of the list. An index has about log n binary digits, so counting its ones takes at most that many steps. Over the whole list the time is O(n log n). We keep a total and a few single numbers, so the extra space is O(1).
