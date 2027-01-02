## Read both strings again for every line

Any letter can become any other, so there are too many edited strings to try. But we don't have to search the strings. We can search the alphabet, which has only 26 letters.

**One shared letter.** Pick a letter. Every character that isn't already that letter must change. Try all 26 and keep the cheapest.

**One string first.** Suppose every letter of `a` comes before every letter of `b`. Then we can draw a line in the alphabet just after the latest letter of `a`. All of `a` is at or before the line, and all of `b` is past it. So instead of guessing edits, we guess the line.

Once the line is fixed, the changes are forced. A letter of `a` past the line must change, and so must a letter of `b` at or before it. Each takes one change, and every other letter can stay.

The picture below uses `a = "dabca"` and `b = "deda"`. Watch the red letters swap from `a` to `b` as the line moves.

<figure data-figure="reread"></figure>

The order with `b` first needs no second reading. What is on the wrong side for one order is on the right side for the other. So it changes exactly the letters that aren't red.

The line can't go after `z`, because nothing in the alphabet is left for the later string. That leaves 25 lines. Allowing `z` breaks on `a = "m"`, `b = "aazz"`: it returns 1, but the answer is 2.

With 26 shared letters and 25 lines, we read both strings up to 51 times. That is O(26 · (n + m)) time. Listing the positions that must change takes O(n + m) space.

## Count the letters and sweep a dividing letter

Most of that reading is repeated. To price a line we never need to know where a letter sits, only how many there are on each side. So read each string once and count its letters.

Now move the line one letter later. Only the letters it passes change sides. Add their counts to the two numbers of letters at or before the line, and the rest follow by subtraction. Adding up as you go like this is a running total, or prefix sum.

The picture below prices the same two strings from their counts. Each step moves one column across the line. Once every letter is at or before it, later lines change nothing, so the code stops.

<figure data-figure="sweep"></figure>

The cost of one order is the red counts added up. The third rule comes from the same counts: keep one column and change everything else.

### Why nothing is missed

If a pair of edited strings follows one of the first two rules, some line separates them. We price every line in both orders, at the fewest changes that line allows. The third rule is priced for every letter. So the smallest price is the answer.

Two slips are common:

- Counting only the letters of `b` before the line, and not those on it. Both strings would then hold that letter, but the rule is strict. On `a = "ab"`, `b = "bc"` this returns 0, and the answer is 1.
- Trying only the order with `a` first. On `a = "zz"`, `b = "a"` this returns 1, but `b` already comes first, so the answer is 0.

### Cost

Counting reads each character once, for O(n + m) time. Pricing takes 26 letters and 25 lines, however long the strings are. The counts are 26 numbers for each string, so the space is O(1).
