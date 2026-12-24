## Fix one clash at a time

Lowering one letter's count can make it equal to another letter's. So fixing one clash may start the next. How do we know which letter should lose a character?

The order of the characters doesn't matter, only how often each letter appears. So count the letters, and picture each count as a pile of squares. A deletion takes one square off a pile.

Look at two piles of the same height. They can't both stay, so one of them must lose a square. The two are alike: lowering either one leaves the same heights. So the choice we worried about makes no difference, and that deletion is forced.

This gives a simple method. Find two equal piles, take one square off one of them, and look again. Stop when no two are equal. The picture below runs it on `s = "cabdeabcabd"`. Watch pile b: it leaves one clash and lands in the next.

<figure data-figure="one-clash"></figure>

Every deletion was forced, so no other plan uses fewer.

The waste is in looking again. Each deletion is followed by a comparison of every pair of piles. With `k` different letters there are at most `k(k - 1)/2` deletions, and as many pairs to compare each time. That is O(n + k⁴) time and O(k) space. For 26 letters it is still quick, but a larger alphabet makes it slow.

## Largest count first, with a set of taken counts

We don't need to compare every pair again. We can finish the piles one by one, and only remember which heights the finished piles have.

Go from the highest pile to the lowest, and keep the taken heights in a set. If a pile's height is taken, a finished pile is equal to it, so one square must go. Take it from the new pile and check the set again. Stop at a free height and mark it as taken, or stop at zero.

The picture below runs this on the same example. The last column holds the taken heights. Compare each crossed square with that column: its height was already taken.

<figure data-figure="free-height"></figure>

This is a greedy method: it takes the smallest drop for each pile and never goes back.

### Why it's correct

It deletes for the same reason as before. A square goes only when two piles are equal, so each deletion is forced. At the end every pile left has a height of its own.

The order isn't what makes the answer right. Any order gives the same total. Going from the largest makes it easy to follow, because every finished pile was at least as high as the next one.

### Two traps

Dropping a pile once isn't enough. The height below may be taken too, so check again after every drop. The picture below shows the mistake on `s = "aabbcc"`.

<figure data-figure="lowered-once"></figure>

Zero is never taken. Letters that are gone don't count, so any number of piles can reach zero. On `s = "abc"`, two letters must go completely. Code that puts zero in the set pushes the last pile below zero and returns 3, but the answer is 2.

### Cost

Counting reads the string once, which is O(n). After that there are at most 26 counts to sort, and each deletion is one step, so the walk takes at most `n` more steps. The total is O(n) time. The counts and the set hold at most 26 numbers each, so the space is O(1).
