## Scan the cuisine on every question

One change can give a cuisine a new best food, or take the best one away. The simplest answer is to look again each time.

Keep two things: each food's rating now, and the list of foods in each cuisine. A change overwrites one rating. A question walks the cuisine's list and keeps the best food, by rating and then by name.

The picture below runs the third example. Watch the brace: it marks the foods each question reads.

<figure data-figure="scan"></figure>

This is correct, because it looks at every food that could be the answer. A change takes O(1) time. A question takes O(m), where `m` is the number of foods in that cuisine. With 20,000 foods in a few large cuisines and thousands of questions, that is tens of millions of reads. Space is O(n).

The questions are the slow part, and each one reads a whole cuisine to return a single name.

## One heap per cuisine, with out-of-date entries skipped

A question only wants the best food. So give each cuisine a heap: a structure that always keeps its best entry in front, and takes O(log size) time to add an entry or remove the front one. An entry is a rating and a name. A higher rating goes first, and on a tie the smaller name.

A change is the hard part. The food's old entry can be anywhere in the heap, and finding it would take a search. So leave it there, and add a new entry with the new rating.

Now the heap holds entries that are out of date. The picture below shows what happens if we trust the front anyway, on the test `stale-top`.

<figure data-figure="trusted-front"></figure>

An out-of-date entry does harm only when it is in front. That is also the one place where it is cheap to spot and remove. **So check the front entry against the food's rating now, and drop it if they differ.** Repeat until they agree.

The picture below shows each of those checks on the third example.

<figure data-figure="front-check"></figure>

And here is the whole test, one call at a time. The red entries are out of date. The last one, tofu 3, is still there at the end, because no question ever met it in front.

<figure data-figure="whole-test"></figure>

### Why it's correct

Every change adds an entry, so each food always has at least one entry with its rating now. We drop only entries that disagree with that rating, so the good entry is never lost.

When the front entry agrees, nothing behind it can win. Every other food's current entry is in the same heap, and the heap put this one ahead of it, by rating or by name.

One drop may not be enough. In the third example, two old entries wait in front of the answer, `pho`. Code that drops one and stops returns `ramen`.

### Cost

Let `c` be the number of changes. Building the heaps adds `n` entries and the changes add `c` more, so a heap never holds more than `n + c`. A change adds one entry, in O(log(n + c)) time.

One question may drop many entries. But a dropped entry never returns. There are `n + c` entries in all, and every food keeps a good one, so all the questions together drop at most `c`. That makes a question O(log(n + c)) amortized, meaning averaged over all the calls.

Space is O(n + c), for the ratings and the entries.
