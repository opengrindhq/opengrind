## Count every match

Walk the array and add one for each element equal to `target`. This is correct for any array, sorted or not. It takes O(n) time and O(1) space. It reads every element, even though the copies sit in one block.

## Find the block's two edges

In a sorted array, every copy of `target` sits in one block. Count the values that are less than `target`, and the values that are at most `target`. The difference between those two positions is the number of copies.

Each position is found by a halving search. Search for the first position holding a value at least `target`, then search for the first position holding a value greater than `target`. Subtract the first from the second. When `target` is missing, both searches land on the same position and the difference is 0.

Take `arr = [4, 4, 6, 8, 8, 8, 8, 12]` and `target = 8`. The first search for 8 starts with positions 0 to 8, and it settles on position 3, the first 8. The search for the first value greater than 8 settles on position 7, the 12. The difference is 7 minus 3, which is 4. The answer is 4.

This takes O(log n) time and O(1) space.
