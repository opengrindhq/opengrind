## Count the copies, then pair from the smallest value

Any number in the list could be an original, or the double of another one. In `[5, 10, 2, 4, 2, 1]`, is the 4 the double of a 2, or an original whose 8 is missing? The number alone doesn't tell you.

The plain way is to guess. Call a number an original, take out one copy of its double, and undo the guess if the rest doesn't work out. The guesses multiply with every number, so this is far too slow for a long list.

Look for a number that leaves nothing to guess. Leave zeros aside for now, and take the smallest one. Its half would be smaller still, and nothing smaller is there. So it must be an original, and one copy of its double must be in the list.

Take that pair out. Some other number is now the smallest one left, and the same reasoning applies again. Making the one safe choice at each step, and never undoing it, is called a greedy algorithm.

In code, handle all copies of a value at once:

1. Count the copies of each value.
2. Walk the different values from smallest to largest. If `need` copies of a value are still unpaired, they are all originals.
3. Take `need` copies of the double. If fewer are left, return an empty list.

The picture below runs this on the first example. Watch the two squares above 2: one becomes a double, the other an original.

<figure data-figure="pair-up"></figure>

### When there is no answer

Zero needs its own rule, because it is its own double. Two zeros make one original, so take half of them.

For any other value, check how many doubles are left, not only that there is one. In the next picture, three copies of 3 need three 6s.

<figure data-figure="runs-short"></figure>

A list of odd length can't split into pairs, so the code returns an empty list for it at once.

### Why the answer is right

If the walk reaches the end, every copy sits in a pair of an original and its double. So the originals found really do make the list.

If a double runs out, no other choice could have saved it. Every pair so far was forced.

### The trap: sorting and splitting in half

It is tempting to sort the list and pair the first half with the second half. On `[1, 3, 2, 6]` the sorted list is 1, 2, 3, 6. That pairs 1 with 3, and the method gives up. The 2 belongs to 1, but it sits in the first half. A double can be smaller than another original.

### Cost

Say the list has `n` numbers. Counting them takes O(n) with a hash map, or O(n log n) with a sorted map. Sorting the different values takes O(n log n) at most. The walk visits each value once and adds each original once, so it is O(n). Together that is O(n log n) time. The counts and the answer take O(n) space.
