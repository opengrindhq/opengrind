## Remove each copy in turn

The simplest idea is to remove copies one at a time. While `val` is still in the list, remove one copy. When none are left, return what remains. Each removal searches the list and shifts everything after the removed number, so the work is O(n²) time in the worst case. The extra space is one copy of the list, O(n). With at most 100 numbers this is fine here, but the cost grows quickly.

## Copy across the numbers to keep

Instead of removing numbers you don't want, collect the ones you do want. Make an empty list. Walk through `nums` once. Each number that is not equal to `val` goes onto the list; the others are skipped. Nothing is removed from the list you are walking through, so no number can be missed.

This takes O(n) time, since each number is looked at once, and O(n) space for the answer.

Walk through `nums = [4, 1, 4, 9]` with `val = 4`. The first 4 is skipped. The 1 is kept. The second 4 is skipped. The 9 is kept. The answer is `[1, 9]`.
