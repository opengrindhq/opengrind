## Compare every pair

Check each value against every value after it. If any two are equal, the answer is `true`. This is correct and short to write. But with 100,000 values there are about five billion pairs, so it is O(n^2) time, with O(1) extra space.

## Sort, then check neighbours

Sort a copy of the list. Equal values then sit next to each other, so one pass comparing each value with the one before it finds any repeat. Sorting takes O(n log n) time, and the sorted copy takes O(n) space.

## One pass with a hash set

Walk the list once, keeping a set of the values seen so far. For each value, ask the set whether it is already there. If it is, return `true`. If not, add it and move on. If the walk ends without a hit, every value was different.

Take `[6, 2, 9, 2, 5]`. The walk adds 6, 2 and 9. The next value, 2, is already in the set, so the answer is `true` at position 3. The walk stops there, without looking at 5.

Each value is checked and added once, and a set check is constant time on average, so the whole walk is O(n) time. The set holds up to n values, so the space is O(n).
