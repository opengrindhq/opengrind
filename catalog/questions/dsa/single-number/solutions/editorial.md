## Exclusive-or everything

When you meet a value, you can't tell whether its twin is still to come. The two copies can sit anywhere, so the obvious way is to remember what you have seen.

A set does that. Add a value the first time you meet it, and take it out the second time. The one left at the end is the answer. This takes linear time, but the set can grow to about half the list. The question allows only a fixed amount of memory.

The set does show what we need: meeting a value the second time should undo the first. Can one number do that, with no list of values behind it?

Think of a number as a row of bits. Let a value flip some bits of a running number, `result`: the ones where the value itself has a one. Fold the same value in again, and it flips the same bits back. This operation is exclusive-or, written `^`.

So start `result` at 0 and set it to `result ^ value` for every value. The picture below does this for the second example, `nums = [7, 3, 5, 3, 7]`. Watch what happens to `result` when a second copy arrives.

<figure data-figure="flip-bits"></figure>

### Why it is correct

Look at one bit of `result`. It ends as a one only if it was flipped an odd number of times. The two copies of a value flip it twice or not at all, so together they change nothing. Only the single value's flips are left. They were made on a row of zeros, so `result` ends as that value.

Counting flips doesn't depend on their order, so the copies need not be neighbours. The code never checks whether a value is a first or a second copy. It does the same thing both times. Zero and negative numbers need no special case, as they are rows of bits too.

### Two mistakes

Checking the list two neighbours at a time looks tempting. It works only when equal values sit side by side. On `[4, 9, 4]` it compares 4 with 9 and returns 4, but the answer is 9. The test `far-apart` catches it.

Starting `result` at anything but 0 fails too. The starting number has no twin to undo it, so its bits stay mixed into the answer.

### Cost

Each value is folded in once, with constant work, so this is O(n) time. Only `result` is kept, so it is O(1) space.
