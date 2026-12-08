## Search the jewels text for each stone

Take each stone in turn, and search the jewels string for the same letter. Count the stones that are found. This is correct, and at fifty letters each it is fast enough, so it is a fair first answer. The search is repeated for every stone, though, so the work is about the product of the two lengths, O(J x S) time with O(1) extra space.

## Put the jewels in a set, then check each stone

The jewels never change, so collect them once. Put every letter of `jewels` into a set. Then go through `stones`, and count each letter that is in the set. Each check is a single lookup.

This takes O(J + S) time, and O(J) space for the set. Upper and lower case are kept apart, because the letters are used as they are.

For `jewels` = `mk` and `stones` = `kkkmmx`, the set holds m and k. The first three stones, k, k and k, are all jewels, so the count reaches 3. The next two, m and m, bring it to 5. The x is not in the set, so the answer is 5.
