## Count position by position

There can be far too many sequences to list. Just 10 elements over a billion values already give more than we could ever write out. So we have to count them without building them.

Build a sequence one element at a time. Each later element does one of two things:

- It repeats the value before it. That is 1 choice, and no change is added.
- It switches to another value. That is `values - 1` choices, and one change is added.

Those numbers are the same whatever the last value was. So for each position we only need one fact: how many sequences have used 0 changes, 1 change, 2 changes, and so on. This is dynamic programming: each position's counts come from the counts of the position before.

The picture below uses 5 elements, 3 values and 2 changes. Each step fills one cell. Watch the two tinted cells in the row above: blue is a repeat, and orange is a switch.

<figure data-figure="by-position"></figure>

It is correct because every sequence ends in exactly one of those two ways. None is missed and none is counted twice.

Each of the `length` positions fills `changes + 1` cells, so this is O(length × changes) time. Only two rows are kept at a time, so it takes O(changes) space. With 100,000 positions and 50,000 changes, that is 5 billion cells, which is too slow.

## Binomial times powers

The cells only ever did two things: add, and multiply by the same number. So split the question in two. First ask where the changes are, then ask which values fill the sequence.

Start with the values. Suppose we already know which positions change. The picture below fills in one such case.

<figure data-figure="one-choice"></figure>

The first element has `values` choices, each change has `values - 1`, and each repeat has 1. So one choice of positions gives `values × (values - 1)^changes` sequences. Where the changes sit makes no difference to that number.

Now count the ways to place the changes. The first element can't be a change, because nothing comes before it. That leaves `length - 1` positions, and we pick `changes` of them. The order of picking doesn't matter.

<figure data-figure="places"></figure>

The number of ways to pick some items when order doesn't matter is called a binomial coefficient. The code builds it as `top / bottom`. `top` counts the picks in order, and `bottom` counts how many orders each set of positions has.

### Dividing under a modulus

The answer is kept modulo 998244353, so `top` and `bottom` are only remainders. Ordinary division of remainders gives a wrong result. On `length = 100000, values = 7, changes = 50000` it returns 0, not 941756156.

We multiply by the modular inverse of `bottom` instead: the number that undoes multiplying by `bottom`. Because 998244353 is prime, that number is `bottom^(MOD - 2)`, by Fermat's little theorem. `bottom` is never a multiple of the modulus, because it is a product of numbers up to `changes`, all smaller than the prime.

### Why it is correct

Each valid sequence has one set of positions that change, and one way of filling in its values. So it is counted exactly once.

The easy mistake is to pick from all `length` positions. On `length = 2, values = 3, changes = 1` that gives 12, but the answer is 6.

### Cost

The loop runs `changes` times. The two powers use repeated squaring, which takes O(log MOD) steps. Together that is O(changes + log MOD) time. Only a few numbers are stored, so it is O(1) space.
