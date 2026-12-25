## Check every number up to n

Jumping numbers are rare, and nothing says where the next one is. So the simplest way is to test them all. Go from 0 to `n`, split each number into digits, and keep it when every neighbouring pair differs by exactly 1.

The picture below does this for `n = 90`. Watch how few cells turn green.

<figure data-figure="every-number"></figure>

It is correct, because no number is skipped. But a billion numbers get tested to keep only 3,251. With up to ten digits to compare in each, that is O(n log n) time. The extra space is O(log n), for one number's digits.

## Reuse the numbers already kept

Take the last digit off 121 and 12 is left, which is a jumping number too. That always works, because the pairs that remain still differ by 1. So every longer jumping number is a shorter one with one more digit.

That digit must be one lower or one higher than the last digit. We call the new numbers the **children** of the shorter one. The picture below finds the children of every single digit. Its last stage shows something useful about their order.

<figure data-figure="children"></figure>

So we only ever make numbers that count. We still need a place for the children until their turn comes. Use a queue, a line where numbers join at the back and leave at the front.

Start the queue with 0 to 9. Take the front number and stop if it is above `n`. Otherwise keep it, and add its children that are at most `n`. The picture below runs this for `n = 12`. Watch where 10 and 12 join.

<figure data-figure="grow"></figure>

Going through numbers one length at a time like this is called breadth-first search.

### Why nothing is missed, and nothing needs sorting

Every longer jumping number has exactly one parent, the number without its last digit. The parent is smaller, so it was kept first and added this child. So each number joins the queue once.

The children of a number `x` lie between `10x` and `10x + 9`. Those of a larger number start at `10x + 10` or later. So if numbers leave the queue in increasing order, their children join in increasing order too.

Following each number's children at once breaks this. The picture below shows it for `n = 12`, the test `unsorted-trap`.

<figure data-figure="two-orders"></figure>

### Small slips

- Zero must get no children, or the number 1 is kept twice. `single-digits` catches it.
- The queue starts with all ten digits, even when `n` is 1. The stop at the front handles that, and `example-2` catches a missing stop.
- Adding only the higher digit never makes 10. `upward-trap` catches it.
- Counting 9 and 0 as 1 apart keeps 90. `nine-zero-trap` catches it.

### Cost

Let K be the number of jumping numbers up to `n`. Each joins the queue once and has at most two children, so the time is O(K). The queue can hold a large share of them at once, so it takes O(K) space. For `n` of a billion, K is 3,251.
