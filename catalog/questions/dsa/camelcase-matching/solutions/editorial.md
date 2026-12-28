## Walk the query with one pointer on the pattern

All you see is the query. Nothing tells you which of its letters were inserted and which came from the pattern.

You could try every choice. Each lowercase letter is either inserted or the pattern's, and you check whether the pattern's letters spell `pattern`. That is two choices a letter. A query with 100 lowercase letters has 2^100 combinations, far too many.

Capitals leave no choice. Only lowercase letters can be inserted, so every capital in the query must come from the pattern.

Lowercase letters do leave a choice. The third example has the query `FooB` and the pattern `FoB`. Which `o` is the pattern's? The picture below tries both.

<figure data-figure="which-o"></figure>

So take each pattern letter at the first chance. Taking a later copy only leaves fewer letters for the rest of the pattern.

Now one walk settles each query. Keep `j`, the number of pattern letters found so far, so `pattern[j]` is the letter needed next. For each letter of the query:

- If it is the letter needed, take it and add 1 to `j`.
- If not, and it is lowercase, it was inserted. Pass over it.
- If not, and it is a capital, nothing can explain it. The query fails.

When the query ends, it matches only if `j` has reached the end of the pattern.

The picture below runs this on the third example. Watch the three ways a query can fail.

<figure data-figure="walk"></figure>

`FBo` has a capital too early, and `FoBT` has a capital too many. `Fo` ends before the pattern does.

One position moves along the query and one along the pattern, both only forward. This is called two pointers.

### Why the first match is safe

Suppose a query can be made some other way, using a later copy of a letter. Give the pattern the first copy instead. It still comes before the next pattern letter, because it only moved left. The later copy becomes an inserted letter. That is allowed, because a letter you can choose to skip is always lowercase. Two copies of a capital are never a choice: the pattern must supply both.

### The trap

It is easy to look only for the pattern's letters, in order. That checks that the pattern is inside the query. It misses what else is in there. The picture below runs that version on the query `FooBarTest` with the pattern `FB`.

<figure data-figure="never-asks"></figure>

The same mistake appears if you stop as soon as the whole pattern is found. The letters after it still have to be lowercase.

### Cost

Write `q` for the number of queries and `L` for the length of the longest one. Each letter of each query is read at most once, with constant work. That is O(q · L) time, at most 10,000 letters here. Apart from the answer, only `j` and one flag are stored, so it is O(1) extra space.
