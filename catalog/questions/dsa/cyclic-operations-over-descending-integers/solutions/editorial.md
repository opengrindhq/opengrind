## Go through the integers once

The arithmetic is easy. The hard part is knowing which operation each integer gets, because an integer doesn't show it.

### Write the operations out

The plain way is to make a list first. Repeat multiply, divide, add, subtract until there are `n` operations. Then pair the first operation with `n`, the second with `n - 1`, and so on, and work out the value.

This is correct, and it takes one step for each integer. But it keeps a list of `n` operations, 5,000 of them for the largest `n`, when only four are different.

### Count the steps done

**The operation depends only on how many steps are done.** Number the places in the order: 0 is multiply, 1 is divide, 2 is add and 3 is subtract. The steps done, `% 4`, give the place of the next integer. `% 4` is what is left after dividing by 4, so after place 3 it goes back to 0.

When the loop reaches the integer `i`, it has used every integer from `n` down to `i + 1`. That is `n - i` steps, so the place is `(n - i) % 4`.

The picture below walks the third example, `n = 8`. Watch the fifth step: with 4 steps done, the arrow goes back to place 0.

<figure data-figure="two-rounds"></figure>

### Why it's correct

The first integer has no steps before it, so it gets place 0, multiply. Each step adds one to the steps done, so the next integer gets the next place. After four steps, the steps done `% 4` is 0 again, which is the restart in the rule. So every integer gets its own operation, in the right order.

The integers may run out in the middle of a round, and nothing special is needed. With `n = 6` the last step is a divide. With `n = 1` there is only one multiply, and the answer is 1.

Round down at every divide, not once at the end. For `n = 3`, keeping the fraction gives 2.5, not 2. Rounding only at the end repairs that one, but it gives 7 for `n = 10`, where the answer is 6.

### Two ways to get the place wrong

The first is to forget the `% 4`. Then the place runs past 3 and never comes back. The first four steps are still correct, so `n = 5` is the smallest test that shows it.

<figure data-figure="no-restart"></figure>

The second is to use `i % 4`, the integer itself. After place 0 come 3, 2 and 1, so the places run backwards through the order.

<figure data-figure="place-from-integer"></figure>

Be careful with your tests here. For `n = 8` this version returns 3, which happens to be the correct answer.

Going from 1 up to `n` is a third slip. It gives 1 the multiply that belongs to `n`, and returns 3 for `n = 3`, not 2.

### Cost

There is one step for each integer, and each step is a little arithmetic, so this is O(n) time. That is no faster than the list. What you save is the list itself: only the value and the place are kept, so the space is O(1).
