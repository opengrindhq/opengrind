## Sum one way round, take the rest from the total

The loop has two ways between the stops, and together they cover every road exactly once. So if you know the total length of all the roads and the length of one way, the other way is the total minus that.

Put the two stops in order, so the low stop comes first. Add the roads from the low stop up to the high stop: that is one way round. Add all the roads to get the total. The other way is the total minus the first sum. Return the smaller of the two.

Take `distance = [5, 3, 8, 2, 6]`, with `start = 4` and `destination = 1`. The low stop is 1 and the high stop is 4. The roads from 1 up to 4 are 3, 8 and 2, which sum to 13. The total of all five roads is 24. The other way is 24 - 13 = 11. The smaller of 13 and 11 is 11.

The work is one pass over the roads, so the time is O(n). The answer is built from two running sums, so the space is O(1).

Walking both ways in full also works, and it is still linear. Taking the total from the sum is the step that keeps the code short and makes the two ways easy to compare.
