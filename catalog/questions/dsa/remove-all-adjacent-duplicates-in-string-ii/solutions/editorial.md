## Delete one run and start over

Some of the letters that must go are not side by side at first. In `aabbbaa` with `k = 3`, no three `a`'s touch. They do once the `b`'s are gone.

A stretch of equal letters side by side is called a run. The simplest way is to do what the question says. Search the string for `k` equal letters in a row, delete them, and join the ends. Then search again from the start, until nothing is found.

The picture below runs this on `aabbbaa`. Watch the `a`'s: they become neighbours only when the `b`'s go.

<figure data-figure="delete-and-search"></figure>

It is correct, because any order of removals leaves the same string. But every pass reads letters it has read before. There can be `n / k` removals, and each search may read the whole string. For a small `k` that is O(n²) time. The shortened copies take O(n) space.

## Stack of letters with counts

When a run goes, only the letters on its two sides become neighbours. The left one is the last letter we kept. The right one is the next letter we read.

So read the string once and look only at the end of what is kept. Store it as runs, each a letter and its count:

1. A letter that matches the last run raises its count by one.
2. A count that reaches `k` deletes its run. The run before it is last again, with its count unchanged.
3. Any other letter starts a new run with a count of 1.

The picture below walks the same string. Watch what waits under the `b`'s: the two `a`'s keep their count, and the next `a` makes three.

<figure data-figure="runs-on-stack"></figure>

We add and remove runs only at one end, so this is a stack. When the string is over, write each letter as often as its count.

### Only the top can grow

The same letter may also wait lower in the stack. In the second example, `pqqqrrp`, the last `p` meets `r` on top. The other `p` is further down, and the two never touch.

<figure data-figure="same-letter-below"></figure>

### Why it is correct

After each letter, the stack written out is exactly what is left of the letters read so far. No run in it has reached `k`. The next letter stands beside the top run, so that is the only run it can join. Deleting a run as soon as it is full is safe, because the order of removals doesn't matter.

### The trap: one count is not enough

It is tempting to keep the letters and a single count for the last run. After a removal, an older run is last again, and its count is lost. On `abba` with `k = 2` that leaves `aa`, but the answer is empty.

<figure data-figure="count-forgotten"></figure>

That is why every run on the stack keeps its own count.

### Cost

Each letter changes one count or starts one run, and each run is deleted at most once. Writing out the answer takes at most `n` letters. So this is O(n) time. If no two neighbours are equal, the stack holds a run for every letter: O(n) space.
