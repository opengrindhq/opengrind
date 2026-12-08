## Scan for a partner

Every team must total the same amount, so that amount is the whole sum of skills divided by the number of teams. If it does not divide evenly, the answer is -1. Otherwise, take any player. Their partner must have skill equal to the target minus their own skill. Look through the remaining players for one with that skill, pair them, and remove both. If no partner is found, return -1.

Any matching partner works, because two players with the same skill are interchangeable. The method is correct but it scans the list for every player, so it takes O(n²) time and O(n) space. With 100,000 players that is far too slow.

## Sort and pair the ends

Sort the skills. The weakest player must be on a team that totals the weakest skill plus some partner. That total must also be the team of the strongest player, which is the strongest skill plus its partner. The weakest player's partner can be at most the strongest, so the total is at most weakest plus strongest. The strongest player's partner can be at least the weakest, so the total is at least that. Together they force the total to be the weakest plus the strongest, and force the weakest to partner with the strongest.

So the method is: sort, pair the first with the last, the second with the second last, and so on. Each pair must total the weakest plus the strongest. If any pair does not, return -1. Otherwise add up the products.

Walk-through on `[5, 1, 4, 2]`. Sorted, it is `[1, 2, 4, 5]`. The weakest plus the strongest is 1 + 5 = 6. The pairs are (1, 5) and (2, 4), and both total 6. The products are 5 and 8, so the answer is 13.

Sorting takes O(n log n) time. The scan afterwards is linear, so the total is O(n log n). The space is O(n) for the sorted copy.
