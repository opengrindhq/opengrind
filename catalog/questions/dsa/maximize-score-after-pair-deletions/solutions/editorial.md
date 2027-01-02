## Try every order of removals

Each removal offers three choices, and each choice changes which pairs you can take next. The pair that scores most now may strand a better pair later.

The safe start is to try everything. Take the first two, the last two, or the first and the last. Do the same with what is left, until one or two elements remain. Then keep the best total.

The picture below does this on the first example. Each row is one route: the two pairs it takes off, the number that stays, and the score.

<figure data-figure="every-order"></figure>

Nothing is missed, because every legal order is a route. But each removal multiplies the routes by three, so there are about 3^(n/2) of them. Each adds up at most n numbers, so this is O(n × 3^(n/2)) time. The copies kept along one route take O(n²) space.

Remembering the answer for each stretch of the array would avoid the repeats. There are still about n²/4 stretches. For 100,000 elements that is 2.5 billion.

Look at the last step again. Three routes leave the 3. They take the other four numbers in different ways, and all three score 13.

## Keep the leftover block

Every element that comes off is counted once, whatever the order. So the score is the total of the array minus what stays. To score the most, leave the least.

What can stay? Each removal takes two elements, so an odd length leaves one and an even length leaves two. Removals touch only the ends, so the two that stay are neighbours.

Can we leave any element we like? The picture below tries each one on the first example, which has an odd length. Watch how the elements on each side come off.

<figure data-figure="one-stays"></figure>

With an even length, the block that stays is two neighbours. The second example has six elements. Its smallest element is 1, but the 1 can't stay alone. Keeping it costs at least 8, while keeping 5 and 2 costs 7.

<figure data-figure="two-stay"></figure>

So the code adds up the array, finds the smallest block of one or two, and subtracts it.

### Why every block can stay

Take away the block, and an even number of elements is left to remove. So the two sides have counts that are both even or both odd. If both are even, each side comes off in twos. If both are odd, take the first and the last together, and both sides become even.

No order can beat this. Every legal order leaves some block of this size, and we subtract the smallest one.

### The near miss

Subtracting the smallest single element looks right, and it works for odd lengths. On `nums = [1, 5, 5, 1]` it returns 11, but the answer is 6. Two neighbours must stay, and the cheapest two add up to 6.

Negative elements need no special case. Removals are forced, so the score can be negative, and the same subtraction gives it.

### Cost

One pass adds the elements and one pass checks the blocks, so this is O(n) time. We store only the total and the smallest block, so it is O(1) space.
