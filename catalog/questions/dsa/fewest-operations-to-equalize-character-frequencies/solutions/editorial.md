## Price every choice of letters to keep

We don't know how many times each letter should end up appearing. We also don't know which letters should survive.

So fix the first unknown. Pick a target count `f`, and try every `f` from 1 to the length. Each letter in the string is then either kept at exactly `f`, or cleared until none are left.

Only the counts matter, never the order of the letters. Take a letter that appears `count` times:

- **Cleared**, it costs `count` operations, one for each occurrence.
- **Kept**, it costs one delete for each occurrence above `f`, or one insert for each one missing.

A change can save some of those inserts. An occurrence that has to go costs one operation anyway. Change it to the next letter instead of deleting it, and it fills a gap there for free. So each letter **passes on** what it gives up: all of its count if cleared, only the part above `f` if kept.

The picture below runs this on `bbbc`, which has three `b` and one `c`. Each step fixes a target and prices every choice of letters to keep.

<figure data-figure="every-choice"></figure>

Target 2 with both letters kept costs 1. The extra `b` becomes the missing `c`.

This tries every target and every choice, so it is correct. But `k` distinct letters give 2ᵏ − 1 choices. With all 26 letters, that is about 67 million for each target. The time is O(n × 2ᵏ × k). The list of costs for one target takes O(2ᵏ) space.

## Pick a target count, then pass over the letters

Look at what the next letter needs to know. It needs the cost so far, and how many occurrences the letter before can pass on. That second number depends only on whether the letter before was cleared or kept. Older choices no longer matter.

So for a fixed target, carry just two totals from letter to letter:

- the cheapest cost so far with this letter cleared
- the cheapest cost so far with this letter kept at `f`

To clear a letter, take the smaller of the two totals before it and add its count. To keep a letter, try both totals before it. Add what the letter is over or short by, then subtract the gaps that passed-on occurrences fill. Keep the smaller result.

The picture below runs this on `bbbc`. Watch the two totals for `b` feed the two totals for `c`.

<figure data-figure="two-totals"></figure>

Target 4 shows why both totals are needed. Keeping `b` is cheaper on its own, at 1 against 3. Yet keeping `c` is cheaper after `b` is cleared, because all three `b` move over.

Solving each letter from stored answers for the letter before is called dynamic programming.

### Why nothing is missed

Three facts make two totals enough:

- **One step is as far as a change needs to go.** Moving an occurrence two letters costs 2, the same as a delete and an insert.
- **An absent letter can stay absent.** Filling it takes `f` operations. At best they save deletes, one for one.
- **The smaller total is safe.** Two plans in the same state pass on the same amount, so the cheaper one stays cheaper.

A kept letter must not pass on everything it had. On `bbbbcc`, that mistake returns 0, but the answer is 1. Trying only the counts already in the string, 4 and 2, returns 2 there. The best target is 3.

Settling each letter alone fails too. On `aaaabbbbbccdd`, taking the cheaper of keeping and clearing one letter at a time gives 4. The answer is 3.

### Cost

There are `n` targets, and each passes over at most 26 letters with constant work. That is O(26 × n) time, about 520,000 letter steps for the longest string. The counts take 26 numbers and the rest is a few variables, so the extra space is O(26), a constant.
