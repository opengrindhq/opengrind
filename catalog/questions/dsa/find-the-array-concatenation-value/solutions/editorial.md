## Remove both ends each time

The rules tell us exactly what to do. The hard part is keeping track of what is left as numbers disappear from both ends.

The simplest way is to do just that. Copy the array, then take out its last and first numbers. Write the first number's digits, then the last number's, and read the result as one number. Add it to the total.

When only one number is left, take it out and add it as it is. Stop when the copy is empty.

The picture below runs this on `[15, 8, 30, 6, 49]`. Watch the pink numbers. They are the ones that had to shift when the front number was taken out.

<figure data-figure="remove-ends"></figure>

It is correct, because it follows the rules word for word. But taking a number out of the front can move every number behind it. An array of `n` numbers can need about `n²/4` shifts in all. That is O(n²) time, and the copy takes O(n) space.

All that shifting does nothing for the answer. The numbers move, but they stay in the same order.

## Walk in from both ends

Since the order never changes, we know where the next pair is. It is one place further in from each side, in the array we were given.

So remove nothing. Keep `left` on the first number still unused and `right` on the last. Join the two numbers there, add the value, and move both one place inward. This is called two pointers.

The picture below runs it on the same list. The list stays still, and the crossed-out numbers are the used ones.

<figure data-figure="walk"></figure>

### Why it is right

Everything outside `left` and `right` is used, and everything from `left` to `right` is not. So these two always mark the first and last numbers that are left. Those are the two numbers the rules join next.

### The number in the middle

With an even count, `left` and `right` pass each other and every number has had a partner. With an odd count, they meet on one number. It still has to be added, once and on its own.

The picture below shows a version that forgets it.

<figure data-figure="lost-middle"></figure>

Running the joining loop while `left <= right` is wrong too. It joins the middle number with itself. On `[4, 8, 15]` it adds 88 in place of 8.

### Joining and the total

Joining is easiest as text: write one number after the other and turn the result back into a number. Order matters. Joining 15 and 49 gives 1549, but 49 and 15 gives 4915.

One joined value is at most 1,000,010,000, which fits in 32 bits. The total can be 500 times that, so it needs a 64-bit integer in Java and C++.

### Cost

Each step uses up two numbers, so there are about `n/2` steps. A number has at most five digits, so one join is constant work. That is O(n) time. We store two positions, the total and one short piece of text, so it is O(1) space.
