## Look through the numbers from the start on each get

Handing out new numbers is easy: 0, 1, 2 and so on. But numbers also come back, in any order. Each `get` must still find the smallest free one.

The simplest way is one flag per number that says whether it is taken. `get` looks at 0, then 1, then 2, and takes the first free number. `check` reads one flag, and `release` clears one. Clearing a flag that is already clear does no harm.

The picture below runs one test, one call per step. Watch the brace: every `get` starts again at 0 and passes the same taken numbers.

<figure data-figure="scan"></figure>

It is correct, because every smaller number was looked at first. But one `get` can pass the whole directory, so it takes O(n) time, where n is `maxNumbers`. Taking all 10,000 numbers one after another looks at about 50 million flags. Each `get` on the full directory then looks at 10,000 more. `check` and `release` are O(1), and the flags take O(n) space.

## A counter for untouched numbers and a min-heap of released ones

There are two kinds of free number. Some are untouched: `get` has never handed them out. The others were handed out once and then released.

The untouched ones are easy. They are handed out in order, so they are always one unbroken run at the end. A counter, `fresh`, holds the first of them. That one number stands for them all.

The released ones come back in any order, and we only ever want the smallest. A min-heap does exactly that. It keeps its smallest item in front, and it adds an item or removes the smallest in O(log n).

So which kind goes first? A released number was handed out before, so it is below `fresh`. **Every released number is smaller than every untouched one.** So `get` takes from the heap when it holds anything, and from the counter when it doesn't. When the heap is empty and `fresh` has passed the last number, it returns `-1`.

The picture below runs the same calls. Watch the front of the heap when 0 joins 2, and what happens when 0 is released again.

<figure data-figure="two-sources"></figure>

### Why it's correct

Every number is in exactly one place. It is taken, or in the heap, or at `fresh` or beyond. The heap's front is the smallest released number, and `fresh` is the smallest untouched one. The heap goes first because all its numbers are below `fresh`.

The flags still matter. They answer `check`, and they keep a number out of the heap when it is already free. Without that test, a second `release` stores a second copy. On `trap-double-release`, 0 is then handed out twice in a row.

<figure data-figure="stored-twice"></figure>

The order in the heap matters too. A plain queue would reuse the number released first. On `release-mixed-order`, 2 comes back before 0, so the queue hands out 2 while 0 is free.

### Cost

`get` and `release` each do at most one heap operation, so they take O(log n) time. `check` reads one flag, which is O(1). The flags take O(n) space. The heap holds each released number once, so it takes at most O(n) more.
