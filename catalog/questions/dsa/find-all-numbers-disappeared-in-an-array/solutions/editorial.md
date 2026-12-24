Checking whether one number is in the list is easy. The hard part is doing it for all `n` numbers without reading the whole list again for each one.

## Search the list for each number

The simplest plan takes the numbers 1 to `n` in turn. For each one, search the list from the left. If the search reaches the end without finding the number, it is missing.

In the picture below, each row is one search. Watch the rows of the missing numbers: they are filled from end to end.

<figure data-figure="search-each"></figure>

### Cost

There are `n` searches, and each can check up to `n` values. That is O(n²) time. For 100,000 numbers it can mean billions of checks. It uses O(1) space besides the answer.

## Record the values that appear

Every search reads the same list, and learns nothing for the next search. So read the list once and write down what is there. A number is missing exactly when nothing was written down for it.

Because the values run only from 1 to `n`, the record can be a list of true or false. Call it `seen`. The slot at index `x` says whether `x` appears.

The picture below has two parts. First each value marks its slot. Then `v` walks the slots and asks each one a single question.

<figure data-figure="record-then-ask"></figure>

### Why it's correct

Only the value `x` can mark slot `x`. So after the whole list is read, a slot that is still false belongs to a number that never appeared. Copies do no harm: they mark a slot that is already marked.

The second walk checks every number in the range, the ends included. A tempting shortcut sorts the list and reports only the gaps between neighbours. On `nums = [2, 2, 3, 4, 5, 5]` it reports nothing, but 1 and 6 are missing.

One size matters. The slot for `n` has index `n`, so `seen` needs `n + 1` slots. Slot 0 is never used.

### Cost

Each value is written once and each slot is read once, so this takes O(n) time. The record has `n + 1` slots, which is O(n) extra space.

## Keep the record in the list

The record holds one yes or no for each number from 1 to `n`. The list itself has exactly `n` positions. So the list can hold the record, if we can mark a position without losing the value in it.

A minus sign does that. Give the number `x` the spot at index `x - 1`. When you read `x`, make the value in its spot negative. The value is still there: ignore the minus sign, by taking the absolute value, and you have it back.

In the picture below, follow the arrow from each value to its spot. Then watch which spots never turned blue.

<figure data-figure="mark-the-spot"></figure>

This way of using a list's own positions as the record is called **index marking**.

### Why it's correct

All values start positive, and only `x` can mark the spot of `x`. So a spot that is still positive at the end belongs to a missing number.

A repeated value reaches its spot more than once, so mark the spot only if it is still positive. The picture below runs a version that flips the sign every time, on `nums = [2, 2]`.

<figure data-figure="flipped-twice"></figure>

### Cost

Both loops do a fixed amount of work for each position, so this takes O(n) time. It keeps only a few variables besides the answer, so it uses O(1) extra space. The price is that `nums` is changed. If the caller needs it back, one more pass that takes absolute values restores it.
