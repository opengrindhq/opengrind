## Try every split

Choose which n candidates fly to city A, in every possible way. For each choice, add up the fare for each candidate in their chosen city, and keep the smallest total.

This is correct, since every valid arrangement is one of the splits. But the number of splits is C(2n, n), which grows very fast. With 100 candidates there are more splits than could ever be checked. The time is O(C(2n, n) × n).

## Start in city B, then move the cheapest extras

Put everyone in city B first and add up those fares. Exactly n people must move to city A. Moving one candidate changes the total by `costs[i][0] - costs[i][1]`, and that change does not depend on who else moves. So the best plan is to move the n candidates with the smallest of those differences.

Sort the differences and add the n smallest to the all-B total.

On the first example, `[[8, 3], [2, 9], [5, 5], [7, 1]]`, the all-B total is 3 + 9 + 5 + 1 = 18. The differences are 5, -7, 0 and 6. The two smallest are -7 and 0, so the total is 18 - 7 + 0 = 11.

This takes O(n log n) time for the sort and O(n) space. At 100 candidates that is a trivial amount of work, while the split search does not finish.
