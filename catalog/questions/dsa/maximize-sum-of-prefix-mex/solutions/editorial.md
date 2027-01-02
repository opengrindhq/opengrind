## Try every order

The array can be reordered freely, but there are a huge number of orders, and it isn't clear what a good one looks like.

Scoring one order is easy. Walk it from the left, keep a set of the values seen, and move the MEX up while the set holds it. Add the MEX after every value. The simplest solution scores every order and keeps the largest sum.

The picture below does this for `[1, 0, 7]`. Compare the green row with the others: it starts 0, 1.

<figure data-figure="every-order"></figure>

An array of `N` values has `N!` orders, and each takes O(N) to score. Ten values already make 3,628,800 orders. We need to know what the best order looks like.

## Place one of each value first

Small values matter most, so sorting the array is a natural first try. The picture below walks the sorted order of `[2, 0, 5, 0, 1, 1]`. Watch what the second 0 does.

<figure data-figure="sorted-stall"></figure>

A repeat never raises the MEX. Yet it takes a slot, and the value we are waiting for comes later. The sorted order scores 12.

So put one copy of each value first, smallest first, and the spare copies last. This is a greedy order: each slot takes the value that helps right now.

In the next picture, filled cells are what each slot earns. Crossed cells are what no order could earn.

<figure data-figure="staircase"></figure>

The sum is now 15. At the end every cell is either filled or crossed out.

### Why no order does better

Let k be the MEX of the whole array. Two limits hold in every order:

- A MEX of m needs 0 to m - 1 in the prefix. That is m values, so the first i values have a MEX of at most i.
- The value k is not in the array, so no prefix has a MEX above k.

Our order reaches the lower of the two limits in every slot. It earns 1, 2, up to k, and then k each time. No slot can earn more, so no order has a larger sum.

### Cost

Sorting takes O(N log N) time, and the new order takes O(N) space.

## Find the gap, then add up

The staircase has the same shape for every array. It climbs to k and then stays flat. So we only need k and `N`, not the order.

To find k, put the values in a set. Then ask for 0, 1, 2 and so on until one is missing.

<figure data-figure="find-gap"></figure>

Here k is 3. Now count the cells of the staircase in two parts:

- The first k slots earn 1 + 2 + ... + k, which is `k × (k + 1) ÷ 2`.
- The other `N - k` slots earn k each, which is `(N - k) × k`.

<figure data-figure="two-parts"></figure>

If the array has no 0, k is 0 and both parts are 0. That is right, as every prefix has MEX 0.

Be careful to count up to the first gap, not to count the different values. On `[1, 0, 7]` there are three different values, but k is 2, since the 7 can't fill the place of the 2. Taking k as 3 returns 6, and the answer is 5.

### Cost

Filling the set takes O(N) time. The search for k makes at most `N + 1` lookups, because k can't be larger than `N`. So the time is O(N), and the set takes O(N) space.

The sum can reach 5,000,050,000 for 100,000 values. That doesn't fit in 32 bits, so use a 64-bit integer in C++ and Java.
