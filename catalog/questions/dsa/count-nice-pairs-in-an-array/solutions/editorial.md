## Check every pair

Whether a pair is nice depends on both numbers and both reversals. So it looks as if every number must be tried with every other one.

The simplest way does exactly that. Take positions `i < j`, work out `nums[i] + rev(nums[j])` and `nums[j] + rev(nums[i])`, and count the pair when the two sums are equal.

The picture below runs this on `nums = [21, 13, 10, 24, 32]`. The grid has a cell for every pair. Nice pairs turn green, and the others are crossed out.

<figure data-figure="test-pairs"></figure>

It is correct, because no pair is skipped. But each test settles only one cell. With 100,000 numbers there are about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow.

## Group by the difference from the reversal

The trouble with the condition is that each side mixes two positions. We can sort that out by moving terms. Start from

`nums[i] + rev(nums[j]) = nums[j] + rev(nums[i])`

and subtract both reversals from both sides:

`nums[i] - rev(nums[i]) = nums[j] - rev(nums[j])`

Now the left side is only about `i`, and the right side only about `j`. So each number has one value of its own, its difference from its reversal. A pair is nice exactly when the two differences are equal.

The picture below works out that difference for each number. Watch the grid: comparing differences marks the same cells as testing every pair.

<figure data-figure="one-key"></figure>

We don't need to compare the differences pair by pair either. Numbers with the same difference form a group, and any two numbers in a group are nice. So the size of each group is enough.

In a group of `size` numbers, each one pairs with `size - 1` others. That counts every pair from both ends, so halve it: `size × (size - 1) / 2`. A group of one gives 0.

The next picture turns the group sizes into pairs.

<figure data-figure="group-pairs"></figure>

The sizes are counted with a hash map, which finds a value by its key. Here the key is the difference, and the value is how many numbers have it.

### Why it is correct

Subtracting the same amount from both sides never changes whether they are equal. So the new condition accepts exactly the same pairs as the old one. Every nice pair lies inside one group, and is counted there once.

It must be the difference, with its sign:

- **The sum doesn't work.** On `[10, 21]`, adding each reversal gives 11 and 33, so the pair is missed. The differences are both 9, and the answer is 1.
- **The sign matters.** In `[13, 31, 4]`, the differences of 13 and 31 are -18 and 18. They are not equal, so the pair is not nice.

### Cost

Each number is reversed once, and it has at most 10 digits. Then there is one pass to count and one over the groups. That is O(n) time. The differences and their counts take O(n) space.

A hundred thousand equal numbers make about 5 billion pairs, so reduce the total modulo 1,000,000,007. In C++ and Java, do the multiplication in 64 bits.
