## Try every letter for each group

Overwriting one character seems to affect its neighbours k places away, and then their neighbours too. So it's hard to see where to start.

Write the text in lines of `k` characters, and the knot comes apart. The character `k` places later is now the one directly below. The picture below does this to the fourth example.

<figure data-figure="columns"></figure>

Going down a column, each character must equal the next. So every column ends as one letter. Nothing ties two columns together, so we can settle each one alone and add up the costs.

What letter should a column become? The simplest way is to try them all. For each entry of `letters`, walk the column and count the characters that differ from it. Those are the ones that would change. Keep the smallest count.

Step through it below. Green characters match the letter being tried, and orange ones don't.

<figure data-figure="every-letter"></figure>

It is correct, because a column has to become one of `letters` and we try each. But it walks a column again for every entry of the list. All the columns together hold `n` characters, so that is O(n × m) time. With 20,000 characters and 20,000 entries, it makes 400 million comparisons. The column being tried is copied out, which takes O(n / k) space.

Dropping repeated entries would help, but each column would still be walked up to 26 times.

## Count letters in each group

Changing a column to one letter leaves alone the characters that already hold it. So the cost is **the column's size minus that letter's count**. One walk down the column gives the count of every letter, and so every cost.

The cheapest letter is the one with the largest count, among the letters we may use. In the picture below, watch column 1. Its most common letter is `x`, which isn't allowed.

<figure data-figure="count-once"></figure>

In code, column `r` holds positions `r`, `r + k`, `r + 2k` and so on. These are the positions that leave the same remainder when divided by `k`. Count their letters, look up the count of each allowed letter, and keep the largest as `best`. Then add `size - best` to the total.

### Why it's correct

Each move changes one character, so a column that becomes the letter `c` needs at least one move for every character that isn't `c`. It needs no more than that. The smallest such cost is the best for the column, and no column's choice limits another's. So the sum of the smallest costs is the answer.

### What goes wrong

- **Keeping a letter that isn't allowed.** On `s = "aaaa"` with letters `b` and `c`, every `a` must go, so the answer is 4. Keeping the most common letter returns 0.
- **Assuming every column is equally long.** When `k` doesn't divide `n`, the later columns are one character shorter. On `"xyzxyzxy"` with `k = 3`, the last column holds two characters, not three. Count the size as you walk.

### Cost

Each character is counted once, which is O(n). Reading the list of letters is O(m), and looking up at most 26 letters for each of the `k` columns is O(26k). The total is O(n + m + 26k) time. There are at most 26 counts at a time, so the extra space is O(1).
