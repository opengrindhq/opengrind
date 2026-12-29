## Write out every text

The screen hides how long each key was held, so many texts fit. The hard part is that there can be far too many to look at one by one.

Cut the screen text into runs, stretches of one repeated letter. A run was typed with at least one letter and at most all it shows. The runs don't affect each other, so every text is one choice for each run.

The picture below writes out every text for `eeeekk` with `k = 5`. Watch the columns: 1, 2, 2, 2 and 1 texts.

<figure data-figure="every-text"></figure>

It is correct, because every choice is tried once. But the number of texts is the product of the run lengths. Forty runs of two letters already give about a trillion.

## Count the short texts run by run

That product counts all the texts without writing any. Only the texts that are too short need removing, and those have few possible lengths, because `k` is at most 2000.

The picture below splits a text into letters that are always there and letters that are a choice.

<figure data-figure="always-there"></figure>

With `r` runs, `r` letters are always there. A text is short when it has fewer than `need = k - r` extra letters. If `r` is already `k` or more, no text is short, and the product is the answer.

Now count the short texts by their number of extra letters, adding one run at a time. A run of `length` letters adds between 0 and `length - 1`. So each new count is a sum of neighbouring counts in the row above. Running totals of that row, called prefix sums, give the sum with one subtraction.

In the picture below, watch grey minus orange. That is always the sum of the blue boxes.

<figure data-figure="window"></figure>

The `add kk` row ends as 1, 2, 2. Those are the short texts, orange in the first picture, grouped by their extra letters. Each text gives one exact number of letters to each run, so it is counted once. Building counts from smaller ones like this is called dynamic programming.

The limit on each run matters. Without it, `eeeekk` seems to have six short texts, and the answer comes out as 2, not 3.

Cutting the runs takes O(n). There are fewer than `k` runs left to count and fewer than `k` columns, so the time is O(n + r · k). The space is O(n + k).

## Count the runs, then subtract the short texts

We can also skip the running totals. First pretend a run can give any number of extra letters. Then all the short texts come from one formula.

In `eeeekk`, up to 2 spare letters go to the e's, to the k's, or stay unused. Write the spare letters as dots, and use one bar to close each run.

<figure data-figure="line-up"></figure>

There are 4 places, and 2 of them hold bars. That is "4 choose 2", or 6, a binomial coefficient. In general, `spare` letters and `r` runs give `spare + r` places, and `r` of them hold bars.

One of the six is `ekkk`, which the screen can't give. A run goes past its limit when it gives `length` extra letters or more. So set `length` letters aside for it, and let the rest go anywhere.

The picture below finds what to take off for each run.

<figure data-figure="past-limit"></figure>

The code subtracts the lower row from the upper one. If two runs go past their limits, the text is taken off once for each, which is once too often. Moving a row that already holds a minus puts it back. This is called inclusion-exclusion.

Now put the two together:

<figure data-figure="spread"></figure>

The binomials come from a table of factorials and their inverses, so each takes constant time. In languages where a remainder can be negative, add the modulus before returning `total - short`.

The worst case is still O(n + r · k) time and O(n + k) space. But a run of `need` letters or more is skipped, so only the shorter runs cost a pass over the row.
