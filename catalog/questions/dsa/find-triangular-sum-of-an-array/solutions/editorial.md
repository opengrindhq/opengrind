## Recurse into the two values above

The rules are easy to follow by hand. The hard part is how much to keep. A list of 1,000 digits has 999 rounds, and each round is a new list.

One way keeps no lists at all. Start from the end: the last digit is the sum of two digits of the round before. Each of those is the sum of two digits from the round before that. Keep asking until you reach the starting digits, which are given. A function that asks itself smaller questions like this is a recursion.

The picture below runs it on `2, 6, 9, 7`. Each box is one digit that was asked for, named by its round and its place. Watch for a box that comes up a second time.

<figure data-figure="calls"></figure>

It is correct, because it follows the rule for every sum. But two neighbours share a digit of the round before, and each asks for it separately. That digit is worked out from scratch both times, with everything under it.

### Cost

Each call makes two more, one round lower. Four digits take 15 calls, and every extra digit doubles that, plus one. So `n` digits take O(2ⁿ) time. At most `n` calls are open at once, which is O(n) space. For 1,000 digits it would never finish.

## Shrink one array in place

Working forward instead, each sum is added only once. We could write each round as a new list, but we can do better.

Look at one digit. It is in at most two pairs: one with its left neighbour, one with its right. Go through the pairs from left to right, and the left pair is always added first. After the right pair is added too, nothing needs that digit again. So the new digit can be written over it.

The picture below runs this on the same digits. The triangle shows every round, as you would write it on paper. Watch each column: at most one of its digits is not crossed out, always the lowest. That digit is what the box in the row holds.

<figure data-figure="one-row"></figure>

Changing a list without making a second one is called working in place. The rounds are `(2, 6, 9, 7)`, `(8, 5, 6)`, `(3, 1)` and `(4)`, and all of them fit in the first row.

### Why no old value is lost

When we write box `i`, the pairs still to come in this round start at box `i + 1`. None of them reads box `i`. The next round should read the new digit, and that is what it finds there.

The direction matters. Going right to left, box `i + 1` has already been overwritten when box `i` needs its old digit. On `nums = [4, 9, 2]` that mistake returns 6, but the answer is 4.

The remainder matters too. On `nums = [9, 9]` the sum is 18, and the digit to keep is 8.

### Cost

The rounds have `n - 1` pairs, then `n - 2`, down to 1. For 1,000 digits that is 499,500 additions, which is quick. In general it is about n²/2, so O(n²) time. The digits stay in the list we were given, so the extra space is O(1). This does change the caller's list. If it must stay as it was, copy it first, which takes O(n) space.
