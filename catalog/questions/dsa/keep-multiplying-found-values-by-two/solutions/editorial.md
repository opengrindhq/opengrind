## Search the list at each step

Keep the current value. Look for it in nums. If it is there, double it and look again. If it is not, that value is the answer. Each look is a full pass over nums, so the time is O(n) per check. The number of doublings is small here: every value that is found is at most 1,000, so at most ten doublings can happen. The total is O(n × k) time, where k is that number, and O(1) extra space.

## Look up the values in a set

Build a set of the values in nums once. Then check the current value against the set. Each check is constant time on average, so the loop costs only one check per doubling. Building the set takes O(n) time and O(n) space.

Walk through the first example, `nums = [8, 1, 4, 16, 2]` with original 1. The value 1 is in the set, so it becomes 2. The value 2 is in the set, so it becomes 4. Then 4 becomes 8, 8 becomes 16, and 16 becomes 32. The set does not hold 32, so the answer is 32. That is five doublings, and the loop checks the set six times.
