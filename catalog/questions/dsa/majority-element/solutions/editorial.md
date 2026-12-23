## Count each value by scanning

The answer fills more than half of the list, but its copies can be anywhere. One look at a value tells you nothing about how often it appears.

The simplest way is to count. Take each value in turn, read the whole list, and count its copies. The first value with a count above half is the answer.

The picture below does this on the fourth example. Watch the second row: it counts the same 3 again.

<figure data-figure="count-all"></figure>

This is correct, because the count is exactly what the question asks about. But each value costs a read of the whole list. That is O(n²) time and O(1) space. At 50,000 values it can take over a billion reads.

A hash map from each value to its count needs only one read of the list. That is O(n) time, but the map can hold O(n) entries.

## Sort and take the middle

Sorting puts equal values side by side. So the majority value becomes one unbroken block, and that block fills more than half of the places.

A block that long can't avoid the middle. Even if it starts at the first place, it reaches the middle. Even if it ends at the last place, it starts at the middle or before it.

The picture below sorts the example, then tries every place such a block could sit. Watch the middle column.

<figure data-figure="middle"></figure>

So return the value at place `n // 2` of the sorted copy, the half rounded down. No counting is needed.

The sort is what makes this safe. In `[1, 7, 7, 2, 7, 3, 7]`, as given, the middle place holds 2, but the answer is 7.

Sorting takes O(n log n) time, and the sorted copy takes O(n) space.

## Candidate and counter

The majority value has more copies than all the other values together. So let two different values leave the list as a pair, again and again. The majority can't run out.

The picture below shows the worst case for it, where every other value takes one copy away.

<figure data-figure="pairing"></figure>

We don't know the majority yet, but we don't need to. Any two different values may leave together, because at most one of them is the majority.

So keep one candidate, and a count of its copies that are still waiting for a pair. Read the list once:

- If the count is 0, the value just read becomes the candidate.
- If the value equals the candidate, add 1 to the count.
- If it differs, it leaves with one waiting copy, so take 1 away.

The picture below runs this on the same list. Each crossed column is a value that left, over the candidate it took a copy of. When the count reaches 0, everything read so far has left, so it turns grey. Watch the wrong guess, 3, lose its place.

<figure data-figure="vote"></figure>

This is called the Boyer-Moore majority vote.

### Why it's correct

Every value either left in a pair or is a waiting copy of the candidate. Pairs of different values can't use up the majority, so at least one copy of it is still waiting. All the waiting copies are equal, so the candidate is the majority.

This rests on the promise that a majority exists. Without it, `[1, 2, 3]` ends with candidate 3. You would then count the candidate in a second read, and accept it only above half.

A shorter rule, returning the first value that repeats, fails. In `[4, 8, 8, 4, 4, 4, 1]` the first repeat is 8, but the answer is 4.

### Cost

Each value is read once, with constant work, so this takes O(n) time. It stores one candidate and one count, so it takes O(1) space.
