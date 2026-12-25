## Try every subset

We don't know the largest OR at the start, and many different subsets can tie for it.

The simplest way is to check every subset. Each number is taken or left out, so `n` numbers give 2ⁿ − 1 non-empty subsets. For each one, work out its OR. A larger OR than any before starts the count again at 1. An equal OR adds 1 to the count.

The picture below does this for the first example, `[6, 1, 1]`. Watch the green under the 6: it goes as soon as a 7 appears.

<figure data-figure="every-subset"></figure>

This is correct, because every subset gets checked. It reads up to `n` numbers for each of 2ⁿ subsets, so the time is O(n · 2ⁿ). It keeps two numbers, which is O(1) space.

With 16 numbers that is about a million steps, which is fast enough here. But each extra number doubles the work, and at 60 numbers it would never finish.

## Add the numbers one at a time

Two facts give a better way.

Taking one more number never lowers an OR, because it can only add bits. So **the largest OR is the OR of all the numbers**.

And two subsets with the same OR will always change in the same way. Whatever number comes next, their new ORs are equal too. So we don't need the subsets, only **how many have each OR**.

Now add the numbers one at a time. Each earlier subset leaves the new number out and keeps its OR, or takes it and may move to a larger one. The new number also makes a subset on its own.

The picture below does this for `[1, 2, 2, 2]`. In the last step, three subsets share OR 3, and one addition counts them all.

<figure data-figure="one-by-one"></figure>

### Why it's correct

Every subset has a last number. It is counted when that number is added, on its own or with an earlier subset. After that, each new number is left out or taken, which gives two different subsets. So each subset is counted exactly once, under its own OR. The answer is the count under the largest OR.

### Three slips to avoid

A number that adds no new bit looks useless, so it is tempting to refuse it. The picture below runs that idea on the test `redundant-middle-trap`.

<figure data-figure="skip-no-new-bit"></figure>

Don't remove repeated values either. On the test `two-equal`, `[5, 5]`, that leaves one subset. The answer is 3: the first 5, the second 5, or both.

Don't change the counts while you still read them. A number could then be taken twice by the same subset. On `[6, 1, 1]`, that can give 4 instead of 3. The code writes to a copy, `grown`, and reads from `ways`.

### Cost

Call `D` the number of different ORs. Each number visits every OR once, so the time is O(n · D). The map holds one count for each OR, so the space is O(D).

Every value is below 2¹⁷, so `D` is below 2¹⁷ however long the list gets. That is what the brute force lacks.

At 16 numbers the gain is modest. If every subset has its own OR, there are about 65,000 updates, against the brute force's million steps. Either approach passes.
