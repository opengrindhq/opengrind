## Try every single change

Each digit has only one other value it can take. So a number with four digits has just four possible changes. What's hard to see at first is which of them helps most.

We don't have to know. Change each digit in turn, build the new number, and keep the largest. Start the best at `num` itself, because changing nothing is allowed.

The picture below does this for `num = 9966`. Watch the best number, and whether the changed digit goes up or down.

<figure data-figure="every-change"></figure>

Starting from `num` matters when every digit is a nine. For 999 every change makes the number smaller, so the answer is 999. Code that keeps only the changed numbers returns 996.

This is correct, because every allowed result is compared. For `d` digits there are `d` new numbers, and building each one copies `d` digits. That is O(d²) time and O(d) space. With at most four digits it is quick, but most of the work is not needed.

## Change the leftmost six

In that picture, both nines went down and both sixes went up. The six further left gave the bigger number. The place of a digit explains why.

A six and a nine differ by 3. So a change moves the number by 3 times what its place is worth: 3 in the ones, 30 in the tens, 300 in the hundreds. The picture below works this out for each digit of 9966.

<figure data-figure="place-worth"></figure>

So never touch a nine, and change the six in the largest place. That is the first six you meet from the left. The code walks from the left, makes that six a nine, and stops.

<figure data-figure="scan"></figure>

Taking the best single choice and never looking back is called a greedy approach.

If the walk ends without finding a six, nothing changes. A number of all nines, such as 999, is already as large as it can be.

### Why it's correct

Changing a nine always loses. Changing a six gains 3 times its place, and each place is worth ten times the one on its right. So no other single change can beat the first six from the left.

Two mistakes are close to this one:

- Changing the last six: 9696 becomes 9699, but the answer is 9996.
- Forgetting to stop after one change: 6669 becomes 9999, but only one digit may change, so the answer is 9669.

### Cost

The walk reads each digit at most once, so it takes O(d) time for `d` digits. The digits are copied so one can be changed, which takes O(d) space.
