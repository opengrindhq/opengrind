## Check every number

Numbers made only of 2s and 5s are rare, and the limit can be 10^16. The simplest way is still to test them all. Go from 1 to `limit - 1`, read each number's digits, and keep it when every digit is 2 or 5.

The picture below does this for `limit = 60`. Watch how much grey lies between the green cells.

<figure data-figure="every-number"></figure>

It is correct, because no number is skipped, and going upward keeps the list in order. But below 10^16 it runs almost 10^16 tests to find only 131,070 numbers. Each test reads all the digits, so this is O(limit log limit) time. Beyond the answer it needs O(log limit) space, for one number's digits.

## Grow valid numbers by appending digits

Call a number valid when all its digits are 2 or 5. Take the last digit off 525 and 52 is left, which is valid too. That always works, because the digits that remain are still 2s and 5s.

So every longer valid number is a shorter valid one with a 2 or a 5 on the end. For a number `x`, those are `x * 10 + 2` and `x * 10 + 5`. We call them the **children** of `x`. The picture below finds them. Its last stage shows something useful about their order.

<figure data-figure="children"></figure>

Now we only make valid numbers. The children still need a place to wait for their turn. Use a queue, a line where numbers join at the back and leave at the front.

Start the queue with 2 and 5. Take the front number. If it is below `limit`, keep it and add its two children at the back. If not, skip it. The code never removes a number from its list: `i` marks where the front is.

The picture below runs this for `limit = 52`. Watch where the children join, and what happens to the branch under 52.

<figure data-figure="grow"></figure>

Going through numbers one length at a time like this is called breadth-first search.

### Why nothing is missed, and nothing needs sorting

A skipped number is at or above the limit, and every number grown from it is bigger still. So skipping loses nothing. Any longer valid number below the limit has a smaller parent, which was kept first and added it.

The order holds too. The children of `x` lie between `10x` and `10x + 9`. Those of a larger number start at `10x + 10` or later. So if numbers leave the queue in increasing order, their children join in increasing order.

This also means the first skipped number could end the loop, since everything behind it is bigger. The code skips the rest one by one, which costs about the same.

### Small slips

- `limit` itself is not allowed. Testing `x > limit` instead of `x >= limit` keeps it. `exact-limit-trap` catches this.
- Following the children of 2 before keeping 5 gives a list that starts 2, 22, 25, 5. `example-1` catches it.
- 2 and 5 need the limit test too. Putting them straight in the answer fails `example-2`, where the limit is 1.

### Cost

Let K be how many numbers are returned. Each kept number adds two children, so the queue handles 2K + 2 numbers in all, each with constant work. That is O(K) time. The queue's list takes O(K) space. For a limit of 10^16, K is 131,070.
