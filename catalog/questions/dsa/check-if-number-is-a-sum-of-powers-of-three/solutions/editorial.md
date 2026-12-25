## Try every set of powers

The number itself doesn't show which powers are in it. The first idea is to stop looking for a clue and try them all.

A power larger than `n` can never help, so list the powers up to `n`. Each one is either in the sum or out of it. Try every such set, and return true when one adds up to `n`.

The picture below does this for 10. Watch the strip of numbers at the bottom.

<figure data-figure="every-set"></figure>

This is correct, because every possible sum is tried. But each extra power doubles the number of sets. For `n` near ten million there are 15 powers, so 32,768 sets. With L powers the time is O(2^L · L), and the space is O(L) for the list and the set.

Most of that work is wasted. Numbers such as 2 and 8 can't be made at all, and the sets don't tell us why.

## Pack in threes and check what is left over

Look at the powers again: 1, 3, 9, 27. **Every one of them except 1 is a multiple of 3.** So if we divide `n` by 3, only the power 1 can cover what is left over.

That settles the power 1 without trying any set:

- 0 left over: the power 1 is not used.
- 1 left over: it is used.
- 2 left over: we would need it twice, so the answer is false.

Now drop what was left over and divide by 3. The powers 3, 9 and 27 become 1, 3 and 9. That is the same question on a smaller number, so ask it again until nothing is left.

The next picture draws 10 as dots, three to a row. Each step packs what the step before had packed, and decides one power.

<figure data-figure="pack-in-threes"></figure>

In code, what is left over is the remainder, `n % 3`. The full packs are `n // 3`, which becomes the new `n`.

### Why it is correct

No step makes a guess. What is left over forces each power in or out, so a set the loop skips could not have worked. If the loop ends, the powers it used add up to `n`. If it finds 2 left over, no set can add up to `n`.

What is left over at each step is a digit of `n` in base three. So the answer is true exactly when no digit is 2.

### Checking only once

On the first example, 8, two dots are left over at once, so the answer is false. It is tempting to check only that first step. The next picture shows why 6 breaks that.

<figure data-figure="two-left-over"></figure>

The 2 can turn up at any step, so the loop must go on until `n` is 0.

### Starting from the largest power

You can also work downwards: take the largest power that fits, subtract it, and repeat. If you need the same power twice, the answer is false. Take care: a power equal to what is left also fits. The next picture takes only powers strictly below it, on 3.

<figure data-figure="skips-equal"></figure>

### Cost

Each step divides `n` by 3, so the time is O(log n). For ten million that is 15 steps at most, not 32,768 sets. We keep only `n` and what is left over, so the space is O(1).
