## Insert each one at the front

A queue gives you elements in one order, front to back. The first K, which we'll call the group, must come out in the opposite order. The rest must keep its order.

The direct way builds a new list. Read the first K elements in order and insert each one at the front of the list. Each lands ahead of the one before it, so the group ends up reversed. Then add the rest at the end.

The picture below runs this on `3, 8, -2, 6, 10, 4` with K = 4. Watch the red part, the elements that shift to make room.

<figure data-figure="front-inserts"></figure>

The result is right, but the shifts add up: 0 + 1 + 2 + 3 = 6 for four elements. For K elements that is about K²/2 shifts. Adding the rest takes one step each, so the time is O(N + K²). With K at 100,000 that is about 5 billion shifts.

The new list holds all N elements, so the space is O(N), all of it the answer itself.

## Set aside, then add back

The shifts happen because each element is placed before we have seen the ones that go ahead of it. So wait. Set the whole group aside first, and place nothing until we hold its last element.

What we set aside has to come back last one first. A stack does exactly that: you add on top and take from the top. So the last one in is the first one out.

First, take K elements off the front and push each one onto the stack. Then pop the stack until it is empty, adding each element to the back of a new queue. When the group is in, add the rest.

In the picture below, watch which element is on top when the taking stops. That one becomes the new front.

<figure data-figure="set-aside"></figure>

### Why it is correct

Take any two elements of the group. The one nearer the front was pushed earlier, so it lies lower and comes off later. Every pair changes order, and that is what reversing means.

The rest never touches the stack. It goes in after the group, in the order it already had.

When K is 0, the stack stays empty and the queue comes back as it was. When K is N, there is no rest to add.

### With one queue only

If you may not build a new queue, the popped elements go to its back. The rest is still at the front, so the group lands behind it. The picture below stops there, on the test `rest-first-trap`.

<figure data-figure="rest-in-front"></figure>

The fix is one more pass. Move the N − K elements of the rest from the front to the back, one at a time. They pass behind the group and keep their own order.

### Two more traps

Setting aside one element too few leaves the Kth element where it was. On `k-two-pair`, `7, 8, 9` with K = 2, nothing moves. The answer is `8, 7, 9`.

Reversing the whole queue passes when K equals N, but it reverses the rest too. On `k-zero`, `4, 1, 2` with K = 0, it returns `2, 1, 4` when nothing should move.

### Cost

Each element of the group is pushed once and popped once, and each element of the rest is added once. No step shifts anything, so the time is O(N). That includes the rest, which has to be copied in either approach.

The stack holds K elements, so the extra space is O(K), besides the queue we return. That is the price: K more places, in exchange for no shifting.
