## Give each list one vote per value

A value qualifies when it shows up in at least two of the lists. Copies inside one list must not count twice, so first turn each list into its set of values. Then every list casts at most one vote for each value.

Add the votes up. A value with two or more votes is in the answer. Each list is read once to build its set, and the tally is a map from value to vote count: O(n1 + n2 + n3) time and space, where the n terms are the three list lengths.

Walk through `[5, 8, 8, 1]`, `[8, 2]` and `[2, 9]`. The sets are {5, 8, 1}, {8, 2} and {2, 9}. The tallies are 5: 1, 8: 2, 1: 1, 2: 2 and 9: 1. Only 8 and 2 reach two votes, so the answer is 8 and 2. The repeated 8 in the first list only added one vote.
