## Convert each number

The integers are easy to list. The work is in writing each one in binary, and in keeping the order.

The simplest way does exactly what is asked. Loop from 1 to `n`, write each integer in binary, and add it to the list. The integers come in increasing order, so the list does too.

Most languages can write a number in binary for you. By hand, halve it again and again and keep the remainders. The picture below does that for 10.

<figure data-figure="halving"></figure>

Each remainder is the last digit of what is left, so the digits come out in reverse. That is why we read them from bottom to top.

Each halving gives one digit, and a number up to `n` has about log n of them. So the time is O(n log n). The list itself holds that many digits, so no method can be faster. Apart from the list, we keep only the number in hand.

## Grow the tree in order

We can also grow each number from a shorter one. Add a 0 to the end of `x` and its value doubles, to `2x`. Add a 1 instead and it becomes `2x + 1`.

Call those two the children of `x`. Start at 1, and the children, their children and so on make a tree. We need to visit it from the smallest number to the largest.

A **queue** does that: a line where new numbers join the back and the next one leaves the front. Take the front number, add its binary form to the list, then put its two children at the back. This is a **breadth-first search**, which finishes all the numbers of one length before the next length.

The picture below runs it for `n = 6`. Watch the queue: it is always in order, with no number skipped.

<figure data-figure="grow"></figure>

### Why it is right

- **The order holds.** While the queue has been in order so far, a number `a` taken before `b` is smaller. So `2a + 1` is less than `2b`, and both children of `a` are smaller than both children of `b`. They also join first, so the order carries on.
- **Nothing is missed or repeated.** Drop the last digit of any number above 1 and you get its only parent, which is smaller. So each number joins the queue once.
- **Stopping is safe.** When the front number is over `n`, everything behind it is bigger still.

### Orders that go wrong

Going down one branch before starting the next visits the same tree in another order. Watch where 11 lands.

<figure data-figure="branch-first"></figure>

Sorting the binary forms as text gives this very same list. Text is compared from its first character, so `100` comes before `11`: their second characters are 0 and 1. But 100 is 4 and 11 is only 3.

### Cost

Each number up to `n` is taken once and written in binary once, so the time is O(n log n). That is no faster than the plain loop. The queue also holds up to about `n` waiting numbers, so it needs O(n) extra space that the loop doesn't.

So for this question the plain loop is the better code. The queue is worth knowing for problems where you can't simply count to the next value, only grow it from an earlier one.
