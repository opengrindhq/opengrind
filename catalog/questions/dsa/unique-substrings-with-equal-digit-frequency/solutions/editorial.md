## Extend from every start

Two things make this question easy to get wrong. A substring can lose its balance and win it back one digit later. And the same text can sit at several places, but it counts once.

The simplest way is to take every pair of start and end, cut out that substring and count its digits from scratch. For 200 digits there are 20,100 substrings, and each can be 200 digits long. Most of that reading is repeated: to count `1122` we read `112` again, though we had just counted it.

So fix the start and move only the end. **Each move adds one digit, so exactly one count goes up by one, and the others are still right.** We empty the counts only when we move to a new start.

After each move, look at the counts of the digits that appear. If they are all equal, the substring is balanced. Then we put its text in a set, a collection that keeps equal texts once.

The picture below runs this on `1122`. Each cell of the grid is one substring: its row is the start, its column the end. Watch the first row. `112` has uneven counts, then one more `2` makes them equal again.

<figure data-figure="extend"></figure>

Of the 10 substrings, two are unbalanced and two are repeats. The set is left with 6 texts, so the answer is 6.

### Why the set is needed

It is tempting to add one to a counter for each balanced substring. That counts places, not texts. The picture below makes this mistake on `1112`. Watch for red, where a text is counted again.

<figure data-figure="positions"></figure>

It returns 8, but three of those are repeats of `1` and `11`. The right answer is 5.

### Why it is correct

- **Nothing is missed.** Every start is paired with every end after it, so every substring is checked.
- **The check is exact.** The counts are always those of the current substring. A digit with a count of 0 isn't in it, so we skip it.
- **Nothing counts twice.** The set compares texts, wherever they were found.

One shortcut breaks this: stopping a row at its first unbalanced substring. On `1122` that stops at `112` and never reaches `1122`. It returns 5, but the answer is 6. Always go to the end of the string.

### Cost

There are about n²/2 substrings. Checking one looks at 10 counts, however long it is, so all the counting is O(n²).

Each balanced text is also cut out to go in the set, and that copies up to `n` digits. When many long substrings are balanced, the copying costs the most: O(n³) time in the worst case. The set may hold most of those texts, so the space is O(n³) in the worst case too.

With at most 200 digits, that is under 1.4 million digits copied, which is quick.
