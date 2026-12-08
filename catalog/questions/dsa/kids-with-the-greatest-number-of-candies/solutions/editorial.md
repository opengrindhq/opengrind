## Compare each kid with the largest count

Only one number decides the answer for every kid: the largest count in the group. Find it once. Then, for each kid, add the spare candies to that kid's count. If the total reaches the largest count, mark the kid `true`. A tie counts, so the test is "at least", not "more than".

The largest count is the right target even for the richest kid. Their own count is part of the maximum, and adding the spare candies to it only makes the total larger.

Take `candies = [1, 4, 4]` with 2 spare candies. The largest count is 4.

| Kid | Count | Count plus 2 | At least 4? | Mark |
|---|---|---|---|---|
| 0 | 1 | 3 | no | false |
| 1 | 4 | 6 | yes | true |
| 2 | 4 | 6 | yes | true |

The largest count takes one pass over the list, and the marks take one more: O(n) time. The output holds one mark per kid, so the space is O(n).
