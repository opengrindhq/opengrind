## Pattern

Combinatorics: split into independent groups, count the orders inside each, then mix them with a multinomial coefficient.

## Key insight

Sick people cut the line into groups that never limit each other. An end group has one order. A middle group has two choices each turn, until one person is left. So start from every line-up and keep each group's allowed share.

## Questions that lead there

1. Show `question`. Who can catch it first here? Who can't?
2. How would you count the orders with no cleverness at all? Show `every-order`, then step through it.
3. Look at the finished rows. What is always true about persons 0 and 1? About 3 and 4?
4. Can what happens in one group hold up another group?
5. So how many orders does a group at the end of the line have on its own?
6. Now put a sick person on both sides. Show `both-sides`, then step through it. Why does the count double?
7. Why doesn't it double on the last turn?
8. Forget the rule. In how many ways can all the healthy people line up?
9. In those line-ups, how often does each arrangement of one group appear? What share of them is allowed?
10. Show `group-by-group`, then step through it. What happens to the count at each group?
11. The count is kept modulo a prime. How do you divide it?

## Traps

- **Doubling the end groups.** Ask: "Can person 0 catch it before person 1?" Let them run `edge-groups-trap`, where it gives 24 and not 6.
- **Doubling for the last person too.** Ask who is next when one person is left. Let them run `three-between-sick`, where it gives 8 and not 4.
- **Forgetting the empty group.** Two sick people side by side leave a group of size 0. Let them run `two-touching-sick`, where a power of minus one spoils the count.
- **Plain division after taking remainders.** It works while the factorials are small. Let them run `sick-in-the-middle`, where it goes wrong.
- **Multiplying the groups' orders and stopping there.** That forgets the mixing. Let them run `example-1`, where it gives 2 and not 24.

## Prerequisites

- Factorials as the number of ways to line people up.
- Remainders, and the modular inverse for a prime modulus.
