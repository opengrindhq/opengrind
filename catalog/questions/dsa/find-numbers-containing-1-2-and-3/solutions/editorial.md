## Look through the kept list for repeats

Each number needs a check of its own, and that check is short. The harder part is to return a number once when the list holds it twice.

Start with the check. Write the number as text and look for `1`, then `2`, then `3`. Their order doesn't matter: 321 passes, and so does 1230. If one digit is missing, the number is out. So 13 fails, because it has no 2.

Now the repeats. Put the numbers that pass in a list, `kept`. Before adding a number, look through `kept` to see whether it is there already. Sort `kept` at the end.

The picture below runs this on the fourth example. Watch the blue cells: each is a kept number compared with the new one.

<figure data-figure="scan-kept"></figure>

The answer is right, but the search grows with the list. If 100,000 different numbers all pass, the last one is compared with 99,999 others. That is about 5 billion comparisons in all, or O(n²) time. The list takes O(n) space.

## Keep the numbers in a set

We never needed to know where the earlier copy was. We only needed each number to be kept once, and a set does exactly that. A set holds each value once, and adding a value that is already there changes nothing.

So the check stays the same, and the search goes away. Add every number that passes to a set called `found`, then sort `found` at the end.

The picture below runs this on the same example, with one row for each number. Watch the row of 13, and then watch `found` when 1203 comes a second time.

<figure data-figure="check"></figure>

### Why it is correct

A number enters `found` only when none of the three digits is missing, which is the rule in the question. Every number in the list is checked, so none that qualifies is left out. The set takes care of repeats, and the sort puts the answer in order.

Two shorter checks look right and fail:

- **Any one of the digits is enough.** On `[14, 25, 36, 12, 1203]` this keeps all five numbers. Only 1203 has all three digits.
- **Look for `123` in the text.** On the first example this misses 321 and returns only 1230. The digits can come in any order.

Sort the numbers as numbers, not as text. In JavaScript, `sort()` with no comparison function puts 123000000 before 321, because it compares them letter by letter.

### Cost

A number here has at most ten digits, so each check is constant work, and all the checks together are O(n). Sorting what was found is the largest part, so the time is O(n log n). The C++ and Java versions use a set that stays in order as it grows, which costs the same O(n log n). The set can hold every number in the list, so the space is O(n).
