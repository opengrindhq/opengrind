## Make the swaps

A swap can join any two positions, so there are many first moves. It isn't clear which ones waste nothing.

We could try every sequence of swaps, shortest first. But a string of 1,000 characters allows about half a million different first swaps. We need to know which swaps are worth making.

So look at the finished string instead. Once its first character is chosen, the second must be the other one, then the first again, and so on. Only two strings of a given length alternate: `0101…` and `1010…`. Call them the two forms.

Pick one form and compare `s` with it. Some ones stand where the form has a zero. Some zeros stand where the form has a one. These are the misplaced characters.

**Swap a misplaced one with a misplaced zero, and both land where they belong.** The picture below does this on the fourth example, for one form and then the other. Watch the purple and orange cells: there are always as many of one as of the other.

<figure data-figure="make-swaps"></figure>

The two numbers are equal because the form holds as many ones as `s` does. Each one that is out of place leaves a place for a one empty, and a zero is sitting there.

### Cost

Each form takes a few passes over the string, so this is O(n) time. The copy of the string and the two lists take O(n) space.

## Compare with each alternating target

Nobody asked for the swaps, only how many there are. Every swap uses up one misplaced one, so the number of swaps is the number of misplaced ones. Count those and make no swaps.

The code calls the form it is comparing with `target`. The picture below reads the same example.

<figure data-figure="count-ones"></figure>

### When a form can't be reached

A swap moves characters. It never changes how many ones there are. So a form is reachable only if it holds as many ones as `s`.

With an even length, both forms are half ones, so both fit or neither does. With an odd length, the form that starts with 1 holds one more. At most one form can fit. The third example shows it.

<figure data-figure="odd-length"></figure>

If neither form fits, the answer is -1. That is the second example.

<figure data-figure="no-form"></figure>

### Why fewer swaps can't work

One swap moves at most a single one to a new place. So it lowers the number of misplaced ones by at most 1. Reaching a form with `k` misplaced ones takes at least `k` swaps, and pairing uses exactly `k`. The finished string must be one of the two forms, so the smaller cost is the answer.

### The traps

**Trying only the form that starts with 0.** On `"1010"` that gives 2, but the string already alternates, so the answer is 0.

**Counting every mismatch.** On `"0110"` each form has 2 mismatches, but one swap fixes both. Count the ones only.

**Skipping the check on the number of ones.** On `"00100"`, no one is misplaced in the form `10101`. The count would say 0, but the answer is -1.

### Cost

Each form is built once and read once, so this is O(n) time. Storing the form takes O(n) space. We could drop it: whether position `i` should hold a one depends only on whether `i` is even. That leaves O(1) space.
