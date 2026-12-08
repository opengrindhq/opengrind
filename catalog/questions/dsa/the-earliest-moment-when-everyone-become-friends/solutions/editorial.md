## Rebuild the groups after each log

Sort the logs by time. After each friendship, throw the groups away and merge again from the first log up to this one. The first log after which one group is left gives the answer. If none does, the answer is -1.

Rebuilding after the `k`th log means `k` merges, so the whole run does about `L * L / 2` merge steps for `L` logs: O(L * L) time, with O(n + L) space. The idea is correct and easy to check, but on the largest test (4,851 logs among 99 people, with the 100th person never linked) it does about 12 million merge steps, which is too slow for the time limit.

## Merge groups in time order

Sort the logs by time, and give every person a group of their own. Read the logs in order. A friendship between two people in different groups merges those groups. A friendship between two people already in one group changes nothing. Each merge leaves one group fewer, so the log that leaves a single group gives the answer. If the logs run out first, someone was never linked and the answer is -1.

Sorting takes O(L log L) time. The merges take nearly constant time each, so the total is O(L log L) time and O(n + L) space.

## Walkthrough

Take the first example: four people, and logs at times 7 (people 2 and 3), 3 (people 0 and 1), and 9 (people 1 and 2). Sorted by time they are 3, 7 and 9.

- Start with 4 groups: {0}, {1}, {2}, {3}.
- Time 3 merges 0 and 1. Three groups are left.
- Time 7 merges 2 and 3. Two groups are left: {0, 1} and {2, 3}.
- Time 9 merges 1 with 2. One group is left, so the answer is 9.
