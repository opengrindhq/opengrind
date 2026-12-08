## Pattern

Counting by a recurrence on the number of friends. The last friend is either single or paired, and each case leaves a smaller problem.

## Key insight

The last friend either stays single, which leaves the same problem for one fewer friend, or pairs with one of the other n - 1 friends, which leaves the same problem for two fewer. So the count for n is the count for n - 1 plus n - 1 times the count for n - 2. Only the two most recent counts are ever needed.

## Questions that lead there

1. How many arrangements are there with no friends at all? With one friend?
2. Take the last friend. What happens if they stay single?
3. What happens if they pair up? How many partners could they have?
4. What do the two cases have in common, and how many friends are left in each?
5. Once you have the counts for the two smaller sizes, what do you need to get the next one?
6. How large does the count get? When do you need to reduce it?

## Traps

- **Forgetting the partner choices.** Ask: how many friends could the last one pair with? Let them run `three-friends`.
- **Never reducing the count.** Ask: at what size does the count first get too big to keep as it is? Let them run `nineteen-friends`.
- **Wrong start for one friend.** Ask: with a single friend, how many arrangements are there? Let them run `one-friend`.

## Prerequisites

- Counting by cases without double counting.
- Reading a recurrence and turning it into a loop.
- Arithmetic modulo a fixed number.
