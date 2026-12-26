## Insert each number in order

We sort by one thing and return another. The order comes from the new values, but the output holds the original numbers.

The simplest way is to build the output one number at a time. Take the next number and start it at the right end. Move it left while the number before it has a larger new value. Then insert it.

The picture below runs this on the first example. Watch how many numbers each new one has to pass.

<figure data-figure="insert-each"></figure>

This is correct. The output is always in order, so once one number is not larger, nothing further left is either. An equal new value also stops the move, so ties keep their input order.

It is slow for long inputs. Each number may be compared with every number before it. For 30,000 numbers that is up to about 450 million comparisons. Each comparison also replaces the digits of an earlier number again. With `d` digits in a number, that is O(n² · d) time. The output takes O(n) space.

## Sort by the new value

The new value of a number depends only on its own digits, never on its neighbors. So we can work out each one once, write it down, and give the comparing to a fast sort.

The value we sort by, in place of the number itself, is called a sort key. The picture below works out one new value at a step, then sorts once.

<figure data-figure="one-sort"></figure>

The new value is a whole number, so a zero in front disappears: 12 becomes 03, which is 3.

### Equal new values

Two different numbers can get the same new value, once leading zeros are dropped. The question says they keep their input order. It is tempting to put the smaller number first instead.

<figure data-figure="tie-by-size"></figure>

A sort that leaves equal items in their input order is called a stable sort. Python's `sorted`, `stable_sort` in C++ and `Arrays.sort` on objects in Java are all stable. The JavaScript version compares input positions when two new values are equal, which has the same effect.

### Whole numbers, not text

Replacing digits is easy on text, so it is tempting to sort the text itself.

<figure data-figure="as-text"></figure>

### Why it is correct

The sort puts smaller new values first, which is the first rule. Being stable, it keeps ties in input order, which is the second. Those two rules fix the place of every number, so there is only one right output.

The number 0 needs care if you take digits off with a loop. It has one digit, and that digit is replaced too. With `mapping = [5, 0, 1, 2, 3, 4, 6, 7, 8, 9]` and `nums = [4, 0, 1]`, 0 becomes 5 and goes last. A loop that stops as soon as the number is 0 never replaces it, and returns `[0, 1, 4]`. The answer is `[1, 4, 0]`.

### Cost

Working out the new values reads every digit once, which is O(n · d) time. The sort makes about `n log n` comparisons of two whole numbers. So the total is O(n · d + n log n) time. Here `d` is at most 9. The new values and the output take O(n) space.
