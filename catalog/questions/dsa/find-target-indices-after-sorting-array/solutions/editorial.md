## Sort and scan

The question asks where the target ends up, not where it is now. In `[6, 4, 4, 9, 1, 4]` the 4s are at positions 1, 2 and 5. Sorting moves them.

The direct way is to do what the question says. Sort a copy of the list, then walk it from the start. Write down every position that holds the target. We walk from left to right, so the positions come out in increasing order.

The picture below runs this on the first example, with target 4.

<figure data-figure="sorted-walk"></figure>

It is correct because it checks every position of the sorted list. If the target is missing, nothing is written down and the answer is empty.

Sorting takes O(n log n) time and the walk takes O(n), so the total is O(n log n). The copy takes O(n) space. With at most 100 numbers this is quick.

But look at the green positions again: they are always one block. The order of all the other numbers never mattered, and sorting worked it out anyway.

## Find where the block starts and how long it is

**Every smaller number comes before the block, and every greater number comes after it.** So the block starts at the number of smaller numbers, and it is as long as the number of copies.

We can count both without sorting. Go through the list once. Let `below` count the numbers smaller than the target, and let `equal` count the copies. In the picture, watch what each number does to the green block.

<figure data-figure="block"></figure>

Now write the positions out. The first is `below`, and there are `equal` of them.

<figure data-figure="write-out"></figure>

### Why it is correct

Take any copy of the target in the sorted list. All `below` smaller numbers are in front of it, and no greater number is. The only others in front are earlier copies.

So the first copy has exactly `below` numbers in front. Positions start at 0, so that is its position. Each later copy has one more in front, which gives the next position. After `equal` copies there are none left, so no position is missed.

If the target is missing, `equal` is 0. No positions are written, and the answer is the empty list.

### Where it goes wrong

- **Using the list as given.** On `[7, 3, 7, 1]` with target 7, the 7s are at 0 and 2. Sorted, they are at 2 and 3.
- **Returning only the first position.** On `[7, 7, 7, 7]` with target 7, the answer has four positions.
- **Starting positions at 1.** On `[2, 1, 3]` with target 1, no number is smaller. The answer is position 0, not 1.
- **Using `<=` for `below`.** The copies are then counted as smaller too. The first example gives 4, 5 and 6, and the answer is 1, 2 and 3.

### Cost

One pass counts, and writing the positions takes at most `n` more steps. That is O(n) time. Besides the answer we keep two counts, so the extra space is O(1).

For 100 numbers you will not notice the difference. The gain is that the time grows in step with the list, and we need no copy.
