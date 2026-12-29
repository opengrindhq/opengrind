## Pair the matching positions, then add the cheapest safe helpers

It's easy to see what is wrong: some index holds the same value in both arrays. Call it a **match**. The hard part is choosing swaps, because one swap changes two places at once.

The simplest way is to try every order of `nums1`, with the cheapest swaps that reach it. Ten different values already have over 3 million orders, and `n` can be 100,000. So we need to know the cost without searching for the swaps.

### What we must pay

A match has to change, so its index is in at least one swap. So we pay that index at least once. The indices of all the matches, added up, are the least we could ever pay.

Often that is all we pay. Two matches with different values fix each other in one swap. If no value fills more than half of the matches, we can pair them off this way. Always pair the two values with the most matches left. In the end none are left, or three with three different values.

Those three can't be paired off. But index 0 costs nothing, so we can swap through it. The picture below pays for each of the three once. If the values at index 0 get in the way, taking the three in another order avoids it.

<figure data-figure="through-zero"></figure>

### When one value crowds the matches

Swapping two matches that hold the same value changes nothing. So the danger is one value that fills more than half of the matches. The picture below runs the count on the fourth example. Watch the two piles.

<figure data-figure="count-matches"></figure>

Three matches hold 9, so three copies of 9 must leave. **Each copy needs a new place, and that place must give another value back.** The other matches are such places, and they are already paid for. Here there is only one, so two more places are missing.

We call the extra places **helpers**. A helper is an index that doesn't match and has no 9 in either array:

- With a 9 in `nums1`, it has no other value to give back.
- With a 9 in `nums2`, the 9 we move there would match.

A helper costs its own index, once. So we take the smallest ones. The picture below asks the indices from left to right. A green column can help, and a red 9 rules its column out. The lower grid shows where each 9 goes and which value comes back for it.

<figure data-figure="find-helpers"></figure>

Taking the cheapest choice each time and never going back is called a greedy method.

### Why nothing cheaper exists

Say the crowded value has `most` matches. All of them must end up with other values. Those values come from places that end up with the crowded value instead, so at least `most` such places are needed. We use every one that's already paid for, then the cheapest of the rest.

That cost can be reached, too. Each copy of the crowded value swaps once with its own new place, so every index is paid once.

If the helpers run out, no swaps can work. The third example shows it: two copies of 2 must leave, and only one place can take one.

<figure data-figure="no-room"></figure>

### The check that is easy to miss

A helper must be checked in both arrays. The picture below runs a rule that looks for the crowded value in `nums1` only, on `nums1 = [7, 6, 2]` and `nums2 = [7, 7, 4]`.

<figure data-figure="wrong-helper"></figure>

### Cost

One pass counts the matches and one looks for helpers, so this is O(n) time. The counts hold at most one entry for each different value, which is O(n) space. The total can come close to 5 billion for 100,000 indices, so C++ and Java keep it in a 64-bit integer.
