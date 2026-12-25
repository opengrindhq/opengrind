## Try both neighbours, and remember

An even number has only one move. An odd number has two, and nothing on its face says which neighbour is closer to 1.

So try both. The fewest moves from an odd number is one move, plus the smaller of what its two neighbours need. An even number needs one move more than its half.

Tried this way, the same numbers keep coming back. From 15, both paths reach 8. So remember each answer the first time, and read it after that. This is recursion with memoization.

The picture below runs it on 15. Watch the answers come back up the tree. A number met again has nothing under it.

<figure data-figure="both-ways"></figure>

It is correct because every allowed move is tried at every number reached.

### Cost

How many numbers can it meet? One number steps to its two neighbours, and they halve to two numbers side by side. Those two also lead to at most two after the next halving, and so on. There are about 31 halvings, with a few numbers at each. So this takes O(log n) time and O(log n) space for the remembered answers.

That is already fast. The waste is smaller: we solve both sides of every odd number, then throw one away. Can we tell which side to take without looking?

## Greedy on the last two bits

Whichever way an odd number steps, the next move is a halving. So compare where the two choices land after it. From 45, going down gives 44, then 22. Going up gives 46, then 23.

The two landing numbers are always side by side, so exactly one is even. **An even number never needs more moves than the odd number beside it, unless that odd number is 1.** So go where the landing number is even.

The picture below runs the rule on 45. At each odd number, watch the two landing places and which one is even.

<figure data-figure="landing"></figure>

### Why the even one is never worse

Compare 22 with 23. In two moves, 23 can reach 11 or 12. But 22 reaches 11 in one move, and 12 in two. So anything 23 can do, 22 can do at least as fast.

Sometimes the half is even too. Compare 24 with 23: 24 reaches 12 in one move, but not 11. That is fine, because 12 is the even number beside 11, so the same argument covers that smaller pair.

The one odd number that wins is 1, because it is already the finish. Only 3 can land there, going down to 2 and then 1. Going up to 4 takes three moves in all, so 3 needs its own check. Without it, `three` returns 3 when the answer is 2.

Always going down fails as well. From 15 it takes six moves, and the answer is five.

### Reading it from the bits

The landing number below is even exactly when the odd number leaves remainder 1 after dividing by 4. In binary, such a number ends in `01`, and the others end in `11`. So the rule is often written as `n == 3 or n % 4 == 1`: go down. Otherwise go up. This is a greedy choice: take the better move now and never go back.

### Cost

An odd number is always followed by a halving, so at least every second move halves the number. That gives O(log n) time. Only the number and the count are kept, so it is O(1) space.

One trap is left in the language. When `n` is `2^31 - 1`, going up gives `2^31`, which doesn't fit in a 32-bit integer. The Java and C++ solutions keep the number in a 64-bit type.
