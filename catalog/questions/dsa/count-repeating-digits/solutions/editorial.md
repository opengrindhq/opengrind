## Compare with every digit to the left

A digit on its own says nothing. Whether it is a repeat depends on the digits before it.

So take the rule as it is written. Turn `n` into text, so we can read its digits from left to right. For each digit, look through the ones to its left. If one has the same value, add 1 to the count and stop looking.

The picture below runs this on 52252. Each column of the grid is one digit, and its cells are the digits to its left. Watch each column: it ends at the first match, in green, or runs out with every cell crossed.

<figure data-figure="look-left"></figure>

Stopping matters. The last 2 has two other 2s to its left, but it is still one repeat. Counting every match would add 2 for it.

With `d` digits, the last one may be compared with `d - 1` others. That is O(d²) time. Here `d` is at most 10, so even this is fast. But the same values get read over and over, and a longer list of digits would make that slow.

## Remember the digits seen

Each look to the left asks the same question: has this value come up before? We can write the answer down as we go, and stop looking back.

Keep the values read so far in a set, a collection that holds each value once and quickly says whether a value is in it. It is called a hash set in most languages. For each digit:

- If the set already has it, the digit is a repeat. Add 1 to the count.
- If not, the digit is new. Put it in the set.

The picture below draws the set as ten boxes, one for each digit value. Watch box 2. The first 2 marks it, and each later 2 finds it marked.

<figure data-figure="seen-set"></figure>

### Why it is correct

When we reach a digit, the set holds exactly the values to its left. Every earlier digit was either put in or already there. So finding a value in the set means the same as finding it to the left.

Check first, then add. If each digit joined the set before the check, it would find itself. Even the single digit 7 would count as a repeat.

Another common mistake is to count values instead of digits. In 1222, only one value repeats, but two digits do: the second 2 and the third 2. The answer is 2, not 1.

### Cost

Each digit needs one look in the set, so this is O(d) time. The set never holds more than ten values. Turning `n` into text takes O(d) space, which is at most 10 characters.
