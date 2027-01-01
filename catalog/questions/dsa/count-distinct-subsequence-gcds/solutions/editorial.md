## Test every candidate on the whole array

An array of `n` elements has about 2^n subsequences. With 100,000 elements, we can't list them.

But the answers themselves are few. A GCD divides every element it was taken from, so it can't be larger than the largest element. That leaves at most 200,000 values to ask about.

So turn the question round. Pick a candidate `d` and ask: can some choice of elements have GCD `d`?

Such a choice holds only multiples of `d`. Collect every multiple of `d` in the array and take the GCD of them all. Call it `g`.

- If `g` is `d`, we have found a choice that works: all of them together.
- If `g` is larger than `d`, every one of those elements is a multiple of `g`. So any choice of them shares `g` too, and none has GCD `d`.
- If there are no multiples, there is nothing to choose.

**So one GCD settles each candidate.** We never try the smaller choices.

The picture below runs this on `[6, 4, 8]`. Watch `d = 1`: it divides all three elements, yet it is crossed out, because they all share 2.

<figure data-figure="scan-all"></figure>

This is correct, but each candidate reads the whole array. With `M` for the largest value, that is O(M × n) time: up to 20 billion checks. The collected multiples take O(n) space.

## Visit only the multiples of each candidate

Look at the last lines of that picture. To test 7, we read all three elements and found nothing. Yet the only multiple of 7 up to 8 is 7 itself.

So go straight to the multiples. First mark which values appear in the array, in a list indexed by value. Then, for each `d`, step through `d`, `2d`, `3d` and so on, up to the largest value. Keep the ones that are marked.

Repeated values need no care. A second 4 doesn't change any GCD, so one mark is enough.

The picture below runs this on the same array. Blue cells are multiples found in the array, and grey ones were visited but aren't there. Watch the lines get shorter as `d` grows. The GCDs on the right are the same as before.

<figure data-figure="step-by-d"></figure>

Listing the multiples of each number in turn like this is the idea behind a sieve, the classic way to find primes.

### The trap: a divisor is not always a GCD

It is tempting to count every number that divides some element. On `[9, 4]` that counts 1, 2, 3, 4 and 9, which is five. But the only multiple of 2 there is 4, and its GCD is 4. The only multiple of 3 is 9, so 3 never appears either. The answer is 3: the GCDs 1, 4 and 9.

So finding a multiple of `d` is not enough. The GCD of all of them must come out as exactly `d`.

### Cost

Marking the values takes one pass over the array. Candidate `d` then visits `M / d` cells. Added up over every `d`, that is about `M × ln M`. For `M` = 200,000 it is about 2.5 million visits, not 20 billion.

The GCDs add little. Within one candidate, `g` only ever shrinks, so the work of all its GCD steps together is small.

That is O(n + M log M) time. The marks take O(M) space, and the collected multiples never take more than that.
