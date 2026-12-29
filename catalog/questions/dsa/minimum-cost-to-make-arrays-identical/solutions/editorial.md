## Try every order

Changing a value costs what you change it by. Rearranging costs a flat `k`, but it can bring a value next to a target it nearly matches. The hard part is knowing which order is worth paying for.

Start with what one payment buys. You may cut `arr` into single elements, so one rearrangement can produce any order at all. The price is `k` whatever the order, so a second rearrangement never helps.

That leaves two costs for an order: the payment, unless it is the order `arr` already has, and the gaps to `brr`. The picture below prices every order of the first example, where `k` is 3.

<figure data-figure="every"></figure>

It is correct, because no order is skipped. But `n` elements have up to `n!` orders, over 3 million for 10. Pricing one takes `n` steps, so this is O(n! × n) time and O(n) space. The lists can hold 100,000 values.

## Keep the order, or pay once and pair in order

Look at the payments in that picture. The first order is free, and all the others cost the same. So there are only two plans to compare:

1. Keep the order and close every gap where it stands.
2. Pay `k` once and use the order with the smallest gaps.

Plan one is a single sum. The picture below works it out on `arr = [5, 9, 2, 6]` and `brr = [4, 2, 8, 12]`, with `k = 3`. Each line in the chart is one element's change, from its value to its target.

<figure data-figure="in-place"></figure>

Several lines cross: one element starts below another and ends above it. The next picture takes 2 and 9 and shows what a crossing costs.

<figure data-figure="trade"></figure>

So **no two changes ever need to cross**. If none cross, the smallest element gets the smallest target, the second smallest gets the second smallest, and so on. Sort a copy of each list, and every element's target is at the same position in the other copy.

Sorting `brr` is not a move. `brr` stays where it is, and the sorted copies only decide who gets which target. Watch the lower grid below: each element lands on its target's real position.

<figure data-figure="pay-once"></figure>

Plan two costs 3 + 6 = 9 and plan one costs 20, so the answer is 9.

### Why it's correct

Any way of finishing either rearranges or it doesn't. If it doesn't, each position costs at least its gap, which is plan one. If it does, it pays at least `k`, and every element still ends on some target.

Take the cheapest matching of elements to targets. If two changes cross, trade their targets, and the gaps don't grow. Repeat until none cross, and you have the sorted pairs. So nothing beats plan two once you pay. This is called an **exchange argument**.

### The traps

**Always paying.** On `arr = [3, 7, 1]` and `brr = [3, 7, 1]` with `k = 4`, plan two costs 4. The lists already match, so the answer is 0. Always compare the two plans.

**Taking the nearest target.** Go through `[5, 9, 2, 6]` in order, and let each element take the nearest free target. The 9 takes 8, so the 6 is left with 12. With the payment that is 11, not 9.

**A 32-bit total.** `k` alone can be 20,000,000,000, and so can the sum of the gaps. Use a 64-bit integer for both totals.

### Cost

Sorting takes O(n log n) time, and the two sums take O(n). So the total is O(n log n) time. The sorted copies take O(n) space.
