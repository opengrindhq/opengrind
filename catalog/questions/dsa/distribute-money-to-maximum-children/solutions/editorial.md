## Greedily allocate eights

Each child must receive at least 1 dollar. If `money < children`, this is impossible, so return `-1`.

Start by giving 1 dollar to each child, leaving `money - children` dollars to distribute. To bring a child to 8 dollars, we must give them 7 more dollars. The number of children who can receive 7 more dollars is `count = (money - children) // 7`, with remainder `rem = (money - children) % 7`.

We then handle three distinct boundary cases:
1. `count == children` and `rem == 0`: Exactly all children receive 8 dollars, with no leftover money. Return `children`.
2. `count >= children`: We have enough money to give all children 8 dollars and still have extra. Because all money must be distributed, the extra money must be given to at least one child, pushing their total above 8. Thus at most `children - 1` children can have exactly 8 dollars. Return `children - 1`.
3. `count == children - 1` and `rem == 3`: Exactly one child has not received 8 dollars, and they have 1 base dollar plus the remaining 3 dollars, giving them 4 dollars. Since 4 dollars is forbidden, one of the 8-dollar children must give up some money so the last child holds something else (for example, 7 and 5 instead of 8 and 4). That leaves `count - 1` children with exactly 8 dollars. Return `count - 1`.

Otherwise, we can safely distribute the remainder among the other non-8 children without making anyone hold 4 dollars. Return `count`.

### Walkthrough

Consider `money = 15` and `children = 2` (Example 1):
1. Distribute 1 dollar to both children. Remaining money is `15 - 2 = 13`.
2. We compute `count = 13 // 7 = 1` and `rem = 13 % 7 = 6`.
3. One child receives 7 additional dollars (total 8), and the remaining child receives 6 additional dollars (total 7).
4. Neither child has 4 dollars, and exactly 1 child has 8 dollars. We return 1.

### Complexity

- Time: O(1), using basic arithmetic operations.
- Space: O(1), using constant extra memory.
