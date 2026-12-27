## Copy the old array first

Finding each new value is easy, because the array says where to look. The hard part is that writing one new value wipes out an old value that another slot may still need. A slot here is the box at one position.

Take `[3, 4, 2, 1, 3]`. Slot 0 holds 3, so it needs the value in slot 3, which is 1. But slots 0 and 4 both name slot 3, and slot 3 names slot 1. The same old value can be needed early, late or twice.

The plainest cure is to copy the array before changing it. Read only from the copy, and write only into `arr`.

In the picture below, watch the orange value. It is always read from the copy, which never changes.

<figure data-figure="read-the-copy"></figure>

Every value is from 0 to `N - 1`, so every read lands inside the array. A slot may name a later slot, an earlier one or itself, and the same step works for all three.

This takes O(N) time, with two reads for each slot. The copy takes O(N) extra space, and the question asks for O(1).

### The trap: dropping the copy

It is tempting to keep the loop and read from `arr` itself. The picture below shows what goes wrong.

<figure data-figure="overwrite"></figure>

Slot 3 needs the 4 that slot 1 held at the start. By then slot 1 has been overwritten with 3. The smallest test that catches this is `[1, 0]`: it ends as `[0, 0]`, not `[0, 1]`.

Going from right to left doesn't help. Then the slots that name later positions read the wrong values.

## Encode old and new values in each slot

Without a copy, each slot must keep its old value and also take its new one. So one number has to carry two.

There is room for both, because every value is below `N`. **Make each slot its old value plus `N` times its new value.** The remainder by `N`, written `% N`, gives the old value back. Dividing by `N` gives the new one.

It works like a clock. Adding whole turns of 12 hours never changes where the hand points. Here the turns count the new value, and the hand still shows the old one.

In the picture below, `N` is 5. Only the top row is stored, and the rows under it show what each slot splits into. Watch slot 1 when slot 3 reads it: it holds 19, but the remainder by 5 is still 4.

<figure data-figure="both-in-one"></figure>

Now every slot holds both numbers. A second pass divides each slot by `N`, which drops the old value and leaves the new one.

<figure data-figure="keep-the-new"></figure>

### Why it's correct

In the first pass, slot `i` is still unchanged when its turn comes, so `arr[i]` is the position to read. The slot it names may have changed already. Its remainder by `N` is its old value either way.

Repeats do no harm. Slots 0 and 4 both read slot 3, one before it changes and one after, and both get 1.

Leaving out the remainder breaks this. On `[2, 3, 0, 1]`, the last slot ends as 7 instead of 3. The division also has to wait for its own pass. Dividing a slot early throws away an old value that a later slot may need.

### Cost

Two passes over the array take O(N) time. The extra space is O(1), a few variables.

The largest number a slot can hold is `N × N - 1`. For `N` of 10,000 that is 99,999,999, which fits in a 32-bit integer.
