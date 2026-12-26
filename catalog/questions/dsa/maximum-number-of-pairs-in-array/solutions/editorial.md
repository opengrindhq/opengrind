## Split each value into pairs and a leftover

Every value may have a partner, but that partner can stand anywhere in the list.

The direct way is to take each value and scan the rest for an equal one that is not used yet. If all 100 values are different, that takes 4,950 comparisons, because every scan runs to the end. This is O(n²) time. It is fast enough here, but it does far more looking than the question needs.

The question asks how many pairs there are, not which copies form them. A 4 can pair only with another 4, and any other 4 will do. So the only thing that matters about a value is how many copies it has. One pass over the list can count that, and no scan for a partner is needed.

The picture below reads the first example. Watch the counts underneath: each box changes one of them.

<figure data-figure="tally"></figure>

### From a count to pairs

Now take one value with many copies. Watch what each second copy does.

<figure data-figure="closes"></figure>

A copy either waits, or pairs with the one that was waiting. So the number of pairs is half the count, rounded down: `count // 2`. The remainder, `count % 2`, is `1` when a copy still waits at the end and `0` when none does.

Do that for each value, then add up the results.

<figure data-figure="split"></figure>

### Why it is correct

Different values never pair, so each value can be split on its own. Two copies of one value can always be removed together, so at most one copy of it can stay. That makes `count // 2` pairs, whichever copies are chosen first. No order of removing gives a different answer.

### Mistakes that look right

**Comparing neighbours only.** Equal values need not stand side by side. The list `[1, 3, 1, 3]` holds two pairs, and this idea finds none of them.

<figure data-figure="neighbours"></figure>

**Counting a value that repeats as one pair.** Six 2s make three pairs, not one. This idea returns `[1, 4]` for them, and leaves four equal values in the list.

**Dropping the odd copy.** For `[5, 5, 5]` the answer is `[1, 1]`. The third 5 is left over, though its value did form a pair.

### Cost

Counting reads each of the n values once, and each update of a hash map takes constant time on average. The second pass reads each count once, and there are at most n of them. That is O(n) time.

The map holds one count for each different value, so it takes O(n) space. Here values run from 0 to 100, so it never holds more than 101 counts. The C++ and Java versions use an array of 101 counters in its place. Values with no copies have a count of 0, which adds nothing to either total.
