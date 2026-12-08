You are given a list of binary strings, each made only of the digits 0 and 1, and two budgets, m and n. Pick as many strings from the list as you can so that together they contain at most m zeros and at most n ones. Each string in the list can be picked at most once.

Return the largest number of strings you can pick. If no string fits, the answer is 0. Equal strings in the list are separate strings, and each can be picked once.

## Constraints

- 1 <= strs.length <= 600
- 1 <= strs[i].length <= 100
- strs[i] consists only of the characters 0 and 1.
- 1 <= m, n <= 100
