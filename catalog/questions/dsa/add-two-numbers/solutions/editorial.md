## Add digit pairs in one pass

The digits run from the ones place upward, which is the order the addition needs. Walk both lists together from their heads. At each step, add the digit from each list that is still present, plus the carry from the step before. Write the ones digit of the total as a new node, and keep the tens digit as the carry.

Keep going while either list has a node left, or the carry is not zero. The second condition matters: two lists that run out with a carry still in hand need one more node. A dummy node at the front of the answer keeps the first node easy to link.

Take `[1, 8]` and `[7, 1]`, which stand for 81 and 17:

| step | digits | carry in | total | node written | carry out |
|---|---|---|---|---|---|
| 1 | 1 + 7 | 0 | 8 | 8 | 0 |
| 2 | 8 + 1 | 0 | 9 | 9 | 0 |

The answer is `[8, 9]`, which is 98.

Each node is visited once, so the time is O(max(m, n)) for lists of lengths m and n. The answer itself takes O(max(m, n)) space, and nothing else is needed beyond a few variables.
