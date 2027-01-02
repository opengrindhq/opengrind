## Try every way to cut

A list of 50 numbers can be cut in three in over a thousand ways. What does each way really choose?

The first piece has no choice. It must start at the first number, or that number would belong to no piece. So we always pay `nums[0]`.

The second piece can start at any later position `i`, and the third at any position `j` after that. Once `i` and `j` are chosen, both cuts are set: one just before each. The total is `nums[0] + nums[i] + nums[j]`.

So try every pair and keep the lowest total. The picture below does this on the first example. The brackets show the three pieces, and each step fills one cell of the grid.

<figure data-figure="every-cut"></figure>

No pair is skipped, so the answer is right. There are about n²/2 pairs, so this takes O(n²) time and O(1) space. With at most 50 numbers that is quick, but most of the sums are wasted.

## Keep the first element, add the two cheapest after it

Look at what a pair needs: two different positions after the first. Nothing else. They can be neighbours, or at the far end of the list. So the other two pieces can start at **any two** of the later numbers, and the best two are the two lowest.

Their order in the list doesn't matter either. Whichever comes first starts the second piece, and the other starts the third.

The picture below sorts a copy of the later numbers and takes the two at the front.

<figure data-figure="cheapest-starts"></figure>

### Why it's correct

Take any other pair of starts. Swap its numbers for the two lowest, and the total never goes up. The new pair is still allowed, because any two later positions are. So no way to cut costs less.

The trap is to take the three lowest numbers in the whole list. On `[9, 1, 2, 3]` that gives 6, but the first piece starts at 9. The answer is 9 + 1 + 2 = 12.

### Cost

Sorting takes O(n log n) time. The sorted copy takes O(n) space.

## One pass, keeping the two lowest

Sorting puts every later number in order, and we use only two of them. So keep just two: the lowest so far and the second lowest so far.

Read each later number once. Three things can happen:

- It is below the lowest. It becomes the lowest, and the old lowest moves to second.
- It is not below the lowest, but it is below the second. It becomes the second.
- It is below neither. We already hold two numbers at least as low, so forget it.

The picture below runs this on the fourth example. Watch the orange line: it only ever drops, and a number read later that is on or above it is not needed.

<figure data-figure="keep-two"></figure>

Two details break a near-miss:

- **Hand the old lowest down.** When 2 replaces 6 in the picture, 6 must move to second. Lose it and the second slot still says 7, so the total comes out as 19 instead of 18.
- **Equal numbers both count.** On `[1, 1, 1]` the two later 1s stand at different positions, so both can start a piece. A 1 that equals the lowest must still be allowed into the second slot.

### Cost

Each number after the first is read once, with at most two comparisons. That is O(n) time. We keep two numbers, so it is O(1) space.
