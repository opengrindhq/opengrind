## Try every pairing

Each value of `first` needs its own partner from `second`. One pick changes what is left for the others, so the values can't choose one by one.

The simplest correct way is to try every pairing. Leave `first` as it is, put `second` under it in every possible arrangement, and keep the smallest total. The picture below does this for the first example.

<figure data-figure="every"></figure>

It is correct, because no pairing is skipped. But `n` values have `n!` pairings: 6 for 3 values, and over 3 million for 10. Adding up one pairing takes `n` steps. That is O(n! × n) time, and O(n) space for the current arrangement. The lists can hold 100,000 values, so we need a reason to skip almost all of it.

## Sort both and pair in order

A tempting shortcut is to let each value take the nearest partner still free. The picture below tries it on `first = [4, 0]` and `second = [3, 7]`. Watch what is left for the 0.

<figure data-figure="nearest"></figure>

The 4 saved a little and the 0 paid a lot. So who should get which partner?

Put all the values on one number line. The cost of a pair is the distance between its two values, so think of it as a walk from the value to its partner. Two walks cross when one starts below the other and ends above it. The very first pairing we tried has a crossing: 2 with 8, and 9 with 1. The next picture shows what it costs.

<figure data-figure="swap"></figure>

Swapping partners at the meeting point changes nothing, and going straight is never longer. Here 14 becomes 2. The third pair, 7 with 4, costs 3 both times, so that one swap turns 17 into 5. The 0 and the 4 above cross too, and swapping them brings 8 down to 6.

So **two walks never need to cross**.

If no walks cross, the smallest value has the smallest partner, the second smallest has the second smallest, and so on. Sort both lists, and each value's partner is at the same position in the other list. The picture below pairs the first example this way.

<figure data-figure="in-order"></figure>

It reaches the same 5 that trying all 6 pairings found.

### Why it's correct

Take any pairing with the smallest total. If two walks cross, swap their partners: the total doesn't go up. Each swap puts more values in the right order, so this ends with no crossings. What is left is the pairing we build, so its total is the smallest too. Changing a best answer into ours without losing anything is called an **exchange argument**.

Some swaps save nothing. Pair 1 with 6 and 2 with 5, and the total is 5 + 3 = 8. Swap to 1 with 5 and 2 with 6, and it is 4 + 4 = 8 again. That is fine: we only need that a swap never costs more.

Equal values are no problem either. Swapping two equal values changes no cost.

### The traps

**Pairing in the order given.** The order of the input says nothing about which values are close. On `first = [5, 0]` and `second = [4, 10]` it gives 11, but the answer is 9.

**Sorting only one list.** The other list is still in no special order. On the first example, sorting only `first` gives 11, and sorting only `second` gives 9. The answer is 5.

**A 32-bit total.** The values fit in 32 bits, but the total can reach 10^14. Three pairs that cost 10^9 each are already too many.

### Cost

Sorting takes O(n log n) time, and adding up the costs takes O(n). So the total is O(n log n) time. The sorted copies take O(n) space, and they leave the caller's lists as they were.
