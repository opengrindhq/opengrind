## Try every deletion

Every number can change the answer, and you can delete any one number from any prefix. That is a lot of combinations to check.

Two things cut it down. Keep a count for each value, and adding a number to the prefix changes one count. Deleting any copy of a value has the same effect, so each prefix needs one try per distinct value.

For each try, take one copy of a value away and look at the counts that are left. If only one count is left, every remaining value appears equally often. The prefix is good.

The picture below does this on the first example. Each box in the lower rows is one copy of a value, and the cross marks the copy taken away. Watch the first four numbers fail and the first five succeed.

<figure data-figure="every-drop"></figure>

It is correct, because no prefix and no deletion is skipped. But each try reads every count. With `d` distinct values, one prefix costs up to `d × d` steps, so the whole list takes O(n × d²) time. On 100,000 different numbers that is far too slow. The counts take O(d) space.

## Track counts and how many values share each count

Start from the end instead. Suppose the deletion worked, and every value left appears `k` times. What did the prefix look like before it? There are only two answers:

- **The deleted number was its value's only copy.** So one value appears once, and every other value appears `k` times.
- **The deleted number was an extra copy.** So one value appears `k + 1` times, and every other value appears `k` times.

Neither case needs to know which value is which. It only needs how many values have each count. So keep a second map from a count to the number of values that have it. This is often called a frequency of frequencies. Also keep `top`, the largest count so far.

Each case then becomes a sum. If one value appears once and `at_top` values appear `top` times, those make up `1 + at_top × top` numbers. If one value appears `top` times and `below` values appear one time fewer, they make up `top + below × (top - 1)` numbers. When the sum equals the length of the prefix, nothing else is in it, so the prefix is good.

The picture below uses the fourth example. Orange marks a copy that can go. Watch the sixth number: both sums miss, so the prefix fails. Then the seventh number makes it good again.

<figure data-figure="two-sums"></figure>

### Why it's correct

Every good prefix fits one of the two cases, so none is missed. A sum that matches the length leaves no room for a value with any other count, so no bad prefix gets through. When every value appears once, `top` is 1, and deleting any number works.

Checking only the first case is the common mistake. On `[1, 1, 1, 2, 2]` it returns 4. The whole list is good, because deleting one 1 leaves two of each.

Don't stop at the first prefix that fails, either. In `[3, 3, 4, 4, 4, 7]` the first four numbers fail, but the first five are good.

### Cost

Each number updates one value's count and two entries of the second map. Then the code works out two sums. That is constant work per number, so O(n) time. The two maps hold at most one entry per distinct value and one per count, so O(n) space.
