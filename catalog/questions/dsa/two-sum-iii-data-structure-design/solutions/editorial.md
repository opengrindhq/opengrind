## Check every pair

Keep every number in a list. `add` appends to it. `find` tries each pair of entries and returns true when one pair sums to the value. Each pair has to be two different entries, so the inner loop starts after the outer index.

Adding costs constant time. A find costs O(n^2) for n stored entries. Space is O(n). This is correct, and it is fine for a few numbers, but it is too slow when many numbers are stored and find is asked often.

## Count each number, look up each partner

Keep a count of each number added. `add` increments one count. A find walks the distinct stored numbers. For each number x, it looks up value minus x. If that partner is a different number and is stored, the answer is true. If the partner is x itself, it needs a count of at least two.

Adding costs constant time. A find costs O(n) for n stored entries, because each lookup is constant time. Space is O(n).

## Walk through example 1

Adds 1, 3 and 5 give counts of one for each. For find(4), the walk starts at 1: its partner is 3, which is stored and different, so the answer is true. For find(7), 1 needs 6, 3 needs 4 and 5 needs 2. None is stored, so the answer is false.
