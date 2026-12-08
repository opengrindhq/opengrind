Gold is kept in chests arranged as a binary tree. The chest at the top is the root. Each chest has at most two chests directly below it, a left one and a right one. Two chests are directly joined when one is the child of the other. An alarm sounds if two directly joined chests are both opened on the same night.

Given the root, return the most gold you can take in one night without setting off the alarm.

## Constraints

- The number of chests is between 1 and 10^4.
- Each chest holds between 0 and 10^4 gold.
