## Check each value against the rest

When you read a number, you can't tell yet if it is unique. Its copy may be at the far end of the list.

The simplest way is to go and look. For each position, compare its value with the others until a copy turns up. If none does, the value is unique, so add it to the total.

The picture below runs this on the fourth example. Each step fills one row of the grid, up to the copy it finds.

<figure data-figure="look-for-copy"></figure>

It is correct, because a value is added only after it was compared with every other number. A repeated value is stopped at each of its copies, so it is never added.

The cost is all that comparing. In the worst case each of the `n` numbers is compared with `n - 1` others. That is O(n²) time and O(1) space. With 100 numbers it is at most 9,900 comparisons, which is fast enough here. A long list would be slow.

Look at the crossed-out numbers. Every copy of 9 went looking, and each one learned the same thing: 9 repeats.

## Count every value in one pass

Whether a value is unique depends only on how many copies the whole list holds. It doesn't depend on which copy you stand on. So count each value once, and judge it once.

1. Read `nums` from start to end. For each number, add 1 to the count of its value.
2. Read the counts. Add every value whose count is 1.

The counts live in a hash map: a table that finds a value's count in one step on average. Counting items this way is called frequency counting.

The picture below runs both passes on the same list. Watch the blue counts in the first pass. Two of them turn orange when a second copy arrives, so adding early would have been wrong.

<figure data-figure="count-then-add"></figure>

The second pass can read the counts in any order, because a sum doesn't depend on the order.

### Why it is correct

After the first pass, every count is final. A count of 1 means the value is in the list exactly once, so it belongs in the total. A higher count means it repeats, so it adds nothing. Each value has one count, so it is judged once.

### The traps

- **Adding each different value once.** On `nums = [10, 10, 3]` that gives 13. But 10 repeats, so the answer is 3.
- **Taking a value back out on every repeat.** This works for pairs, and breaks on a third copy. The picture below runs it on `nums = [9, 9, 9, 4]`.

<figure data-figure="third-copy"></figure>

### Cost

The first pass reads each number once. The second reads each different value once. So the time is O(n) on average. The map holds one count for each different value, at most `n` of them, so the space is O(n).
