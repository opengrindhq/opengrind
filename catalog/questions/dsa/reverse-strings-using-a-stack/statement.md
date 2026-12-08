You are given a list of strings, one per test case. Return a list with the reverse of each string, in the same order.

Reverse each string with a stack: push its letters in order, then take them back off one at a time to build the reversed word. The tests check only the returned list, not how you build it. Every string uses only English letters, upper and lower case.

## Constraints

- `1 <= T <= 10`, where `T` is the number of strings in the list
- `1 <= |S| <= 10^4` for every string `S` in the list
