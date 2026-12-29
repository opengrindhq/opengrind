## List every distance, then take the smallest

The target may appear many times, on either side of `start`. The first one you meet may not be the closest.

So measure them all. Visit every position `i`. When `nums[i]` equals `target`, the position is a match, and its distance from `start` is `|i - start|`. The bars mean the absolute value: drop any minus sign. A match on the left then counts the same way as one on the right.

Put each distance in a list. At the end, return the smallest number in it.

The picture below runs this on the fourth example, `nums = [5, 8, 5, 2, 7, 5]` with target 5 and start 3. Watch the distances list grow by one number for each match.

<figure data-figure="list-distances"></figure>

Position 3 is as close to `start` as a position can be, yet it is crossed out. It holds 2, and only a match can be the answer.

This visits each position once, so it takes O(n) time. The smallest number is then found in one pass over the distances. But the list can hold up to `n` numbers, when every value is the target. That is O(n) space, to return a single number.

## Scan the list once, keeping the closest match

We only ever return the smallest distance. Once a match is beaten by a closer one, it can never be the answer. So there is no reason to store it.

Keep one number, `best`, the smallest distance found so far. It starts at infinity, or a number too large to be a distance, because no match has been found yet. At each match, work out its distance and keep the smaller of the two. This is called a linear scan with a running minimum.

The picture below runs it on the same example. Watch `best`: it changes only when a match is closer than every match before it.

<figure data-figure="scan-once"></figure>

The last match is 2 away, but `best` is already 1. So it stays 1, and that is the answer.

### Why it's correct

Every position is checked, so every match is measured. After each step, `best` is the smallest distance among the matches seen so far. After the last step, that means all of them. The question promises at least one match, so `best` always ends as a real distance.

### Two ways to stop too early

Returning at the first match from the left fails on `nums = [5, 2, 2, 5, 2]` with target 5 and start 3. That match is 3 away, but position 3 holds a 5 too, so the answer is 0.

Searching to the right of `start` first fails on `nums = [4, 4, 3, 4, 4, 3]` with target 3 and start 3. It finds the 3 at position 5 and returns 2. The 3 at position 2 is only 1 away.

### Cost

Each of the `n` positions takes constant work, so this is O(n) time. Only `best` and the current distance are stored, so it is O(1) space.

You could also search outward from `start`, checking both sides at distance 0, then 1, then 2. The first match found is the closest, so it can stop there. When the only match is at the far end, it still looks at every position, so the worst case is O(n) too.
