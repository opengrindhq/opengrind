## Try each piece count with arithmetic

The hard part is a circle. You can't cut a piece until you know how much room its tag leaves. The tag names the total number of pieces. And you don't know that total until you have cut them all.

Break the circle by guessing the total. Say there are `k` pieces. Then every tag is known, so the room in every piece is known too. A tag `<a/b>` takes 3 characters for `<`, `/` and `>`, plus the digits of `a` and of `b`. With a limit of 9, the tag `<2/5>` takes 5, which leaves 4 for the message.

The simplest way to use this is to try `k = 1`, then 2, and so on. For each guess, cut the whole message and see whether it fits. That is correct, but every wrong guess walks the message again. A message of `n` characters could need `n` walks, so it takes O(n²) time.

**A guess can be checked without cutting anything.** Add up the room in the `k` pieces and compare it with the message's length.

The picture below does this for the message "to be or not to be" with a limit of 9. Each column counts the blue boxes, the room left beside the tags. The shaded band is the length of the message. The first column to reach its top is the answer.

<figure data-figure="search"></figure>

Once the count is settled, the cutting happens only once. Every piece takes as many characters as its tag leaves room for, and the last one takes the rest.

<figure data-figure="cut"></figure>

### When one more piece holds less

It looks as if more pieces always hold more. They don't. At 10 pieces, the total in every tag grows from one digit to two, and every piece pays for it.

The next picture keeps the limit of 9, with a message of 37 characters. Watch what happens after 9 pieces.

<figure data-figure="longer-tags"></figure>

So don't give up when the room shrinks. Counts 10 to 13 hold less than 9 did, and 14 is the answer. For the same reason, a binary search on the count isn't safe. A larger count can fail where a smaller one works.

### Checking a guess in constant time

Adding up `k` pieces one by one would be slow again. The sum has a shortcut. Before its own number is written, each of the first `k - 1` pieces has `limit - 3 - digits(k)` characters free. Take away all the digits in the numbers 1 to `k - 1`, and you have what the full pieces hold.

That digit count is a running total. Each time `k` grows by one, add the digits of one more number.

Every full piece must also hold at least one character. The tightest full piece is number `k - 1`, because it has the longest tag. If it has no room for a character, the code skips that count.

### Why it's correct

With `k` fixed, there is only one way to cut the message, since every piece but the last must be exactly full. The count works when the full pieces leave the last one at least one character, and no more than it has room for. We try counts in order from 1, so the first that works is the fewest. No count above `n` can work, because each piece needs a character. If none works, the answer is an empty list.

The digits of each piece's own number matter. Using one tag width for every piece passes up to 9 pieces. It fails on the test `ten-pieces`, where the first nine tags are one character shorter than the last.

### Cost

There are at most `n` counts, and each takes a few sums. A number up to `n` has at most five digits here, so counting its digits is constant work. The cutting happens once and copies each character once. That is O(n) time. The pieces returned take O(n) space.
