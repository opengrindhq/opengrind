You are given an integer n and a list of distinct integers, blacklist. Build an object that picks a random integer from 0 to n - 1, never one that appears in blacklist. Every integer in that range that is not blacklisted must be equally likely to come back.

Keep the number of random draws low: each call to pick should use as few random numbers as you can manage.

Implement the class Solution:

- Solution(n, blacklist, blacklist_size) sets up the object. blacklist_size is the length of blacklist.
- pick() returns a random integer from 0 to n - 1 that is not in blacklist.

## Constraints

- 1 <= n <= 10^9
- 0 <= blacklist_size <= min(10^5, n - 1)
- 0 <= blacklist[i] < n
- All values of blacklist are distinct.
- At most 2 * 10^4 calls are made to pick.
