## Hash every window from scratch

A hash says nothing about where its substring is. We have to work out hashes until one matches, and a long string has many substrings to try.

Call a run of `k` neighbouring letters a window. Take the windows from left to right. In each one, the first letter weighs 1, and each letter after it weighs `power` times more than the one before. Multiply each value by its weight, add, and keep only the remainder.

The picture below does this on `cabbage`, one letter at a time. Watch the hash grow, then start again from nothing at the next window.

<figure data-figure="every-window"></figure>

The first match we meet is the earliest one, so we can stop there. But every window reads all `k` of its letters. With 20,000 letters and `k` = 10,000, that is about 100 million letters read. The time is O(n × k). The space is O(1), not counting the substring we return.

## Roll the hash from the right

Two neighbouring windows share all but one of their letters. So can one window's hash give us the next?

Move the window one place left, and look at the weights. Each letter that stays is now one place further from the front. Its weight is multiplied by `power`.

<figure data-figure="weights"></figure>

So the old hash already holds the letters that stay. It needs three changes:

1. Take out the share of the last letter, which leaves the window. Its weight is always `power^(k-1)`, so we work that out once.
2. Multiply what is left by `power`. That corrects the weight of every letter that stays, all at once.
3. Add the value of the new first letter. Its weight is 1.

Then take the remainder again. This is called a rolling hash.

The picture below hashes the last window in full, then rolls it to the front. Watch the grey letters in the grid: they stay in the window and are never read again.

<figure data-figure="roll"></figure>

### Why we start from the right

Moving right would do the opposite. Each letter that stays would need its weight divided by `power`. But we only keep remainders, and a remainder can't always be divided. With `power` 2 and `modulo` 10, both 1 and 6 become 2 when multiplied. From 2, we can't tell which one to go back to. Moving left only multiplies, so it always works.

### Why nothing is missed

Each window's hash is exact, because working with remainders never changes the remainder of a sum or a product. So every window is compared with the target. The matches are met from right to left, and each one replaces the one before. The last match we keep is the one that starts earliest.

Stopping at the first match is the easy mistake. On `cabbage` it returns `bag`, but `abb` starts earlier.

### Two traps in the arithmetic

Taking out a share can go below zero, as it does in the picture: 4 − 5. Python's `%` still gives a remainder of 0 or more. In C++, Java and JavaScript it doesn't, so add `modulo` before taking the remainder.

The product can also be large. A remainder just under 10^9 times a base of 10^9 doesn't fit in 32 bits. Use 64-bit integers, or `BigInt` in JavaScript.

### Cost

Hashing the last window and working out the top weight takes O(k). Each of the other windows takes a few operations, however long it is. So the time is O(n). We keep a handful of numbers, so the space is O(1), not counting the substring we return.
