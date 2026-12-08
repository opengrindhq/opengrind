## Add one copy of each positive value

Deleting elements is free, so any choice of elements can be pulled together into one run. That means the only thing that matters is which values you keep. Keep each value at most once, since the run cannot repeat a value. Among the values you keep, a negative one only lowers the total, so keep only the positive values.

There is one exception. If no value is positive, the sum of any run is at most the largest element on its own, so return the largest value. This also covers a list that is all zeros.

Use a set to collect the positive values once each, then add them up. The time is O(n) and the space is O(n) for the set.

Take `nums = [4, -2, 6, -2, 3]`. The positive values are 4, 6 and 3, each appearing once, so the answer is 13. Delete both -2s and the run 4, 6, 3 is left.

The values are only between -100 and 100, so a boolean array of 101 flags could replace the set.
