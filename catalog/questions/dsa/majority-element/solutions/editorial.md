## Count each value by scanning

Take each value in turn and count how many places in the whole list hold it. The first value whose count is more than half the list is the answer.

This is correct, since the answer passes the test and nothing else can. But each count looks at every place, so the whole check is O(n²) time and O(1) space. At 50,000 values, that is billions of comparisons.

## Sort and take the middle

Sort the list. A value that fills more than half the places has to cover the middle place after sorting, because a block of more than half the places always spans the middle. So the middle value is the majority.

Sorting takes O(n log n) time, and the sorted copy takes O(n) space.

## Candidate and counter

Keep one candidate and a counter. When the counter is zero, take the current value as the new candidate. Add one to the counter when the value matches the candidate, and take one away otherwise.

A pair of different values cancels out, and the majority value outnumbers all the others, so it can't be fully cancelled. The candidate left at the end is the majority.

Walking `[2, 6, 6, 1, 6]`: the candidate becomes 2 with count 1; then 6 takes it to 0; then 6 becomes the candidate with count 1; then 1 takes it to 0; then 6 becomes the candidate with count 1. The answer is 6.

This takes O(n) time and O(1) space, which is the linear, constant-space answer the follow-up asks for.
