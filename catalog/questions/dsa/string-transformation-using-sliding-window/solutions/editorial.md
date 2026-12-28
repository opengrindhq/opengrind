## Rescan the first k characters

Each step may only touch the first `k` letters still left. That group changes after every step, so sorting the string once doesn't help.

The simplest way is to follow the rule as it is written. Keep the letters still left in a list. Look at the first `k`, find the smallest, remove it and add it to the new string.

The end needs no special case. When fewer than `k` letters are left, the group is all of them. Taking the smallest each time puts them in sorted order.

The picture below runs this on the fourth example, `cbdbaca` with `k = 3`. Watch how few letters are blue at each step.

<figure data-figure="rescan"></figure>

It is correct, but each step reads up to `k` letters, and removing one shifts the letters behind it. With `n` letters that is O(n²) time in the worst case. For 100,000 letters and `k` near 50,000, it means billions of looks. The list of letters left takes O(n) space.

## Count the letters in the group

After the first step, almost nothing in the group is new. One letter leaves and one joins. The others were there a moment ago, so we shouldn't read them again.

What do we need to remember about the group? Copies of a letter are identical, so it makes no difference to the new string which copy leaves. Where the letters sit makes no difference either. A count for each letter is enough.

So keep 26 counts. The smallest letter in the group is the first count, starting from `a`, that isn't zero. Lower that count, then raise the count of the next letter of `s`. This is a sliding window: a group of fixed size that moves along the string by swapping one letter at a time.

The picture below runs this on the same example. Each count is drawn as a pile, one box for each copy. Watch the group stay at three letters until the string has no more to give.

<figure data-figure="keep-counts"></figure>

### Why it is correct

The counts always describe the first `k` letters left. That is true at the start. A step takes one letter out of the group, so the letter just behind the group moves into it. That letter is always the next one of `s` that hasn't joined yet, because letters join from left to right and nothing behind the group is ever removed.

Once every letter of `s` has joined, the group is everything that is left. It shrinks by one at each step, and its letters come out in sorted order, as the rule asks.

### The step people forget

The refill must happen after every removal. The last picture leaves it out and runs `bcda` with `k = 3`.

<figure data-figure="no-refill"></figure>

The first group must also fit the string. When `k` is larger than the string, start with all `n` letters. The code does this with `min(k, n)`.

### Cost

Each of the `n` steps checks at most 26 counts, then changes at most two. So the time is O(n), whatever `k` is. The extra space is 26 counts, which is O(1). The new string itself holds `n` letters.

A min-heap also works. It is a structure that always hands back its smallest item. Each step pops the smallest letter and pushes the next one, for O(n log k) time and O(k) space. It is the better choice when there are too many different symbols to count one by one.
