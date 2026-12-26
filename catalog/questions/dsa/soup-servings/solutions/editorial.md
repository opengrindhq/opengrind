## Memoize every amount with no cut-off

The servings are random, and a long process can go a huge number of ways. We can't list them all.

One turn is easy, though. A turn picks one of four servings, each with chance one quarter. So the answer from any amounts is a quarter of the sum of the answers after each serving.

Every serving is a multiple of 25 ml, so count in units of 25 ml. Round the volume up. A last bit smaller than a unit still takes a serving to empty. For `n = 1` that gives one unit and 0.625. Rounding down gives no soup at all and 0.5.

The process ends when a soup is empty:

- Only A is empty: worth 1.
- Only B is empty: worth 0.
- Both are empty: worth 0.5, half a win.

The picture below runs the first example, `n = 75`. Each step follows one serving. Watch what a serving does when it asks for more than is left.

<figure data-figure="turns"></figure>

With a larger volume, different servings lead to the same amounts. Take 3 of A and 1 of B, then 1 and 3. That leaves the same as taking 2 and 2 twice. What can still happen depends only on the amounts left. So work out each pair once and keep it. This is memoization.

The next picture runs `n = 125`, with a box for each pair. Watch the box for one unit of each: it is worked out once, then read again.

<figure data-figure="once"></figure>

### Cost

With `u` units there are O(u²) pairs, and each reads four others. So time and space are both O(u²). For a volume of 10^9, `u` is 40 million, and the pairs run into the hundreds of trillions. That can never finish.

## Stop once the answer is close enough to 1

The question accepts an answer within 10^-5. That matters, because the answer climbs towards 1 as the volume grows.

Look at the servings in pairs. One takes 3 units of A and 1 of B, and another takes 1 and 3. They balance. The serving of 2 and 2 is fair too. But the serving that takes 4 units of A has no partner that takes 4 of B. On average a turn takes 62.5 ml of A and only 37.5 ml of B.

The picture below runs `n = 125` again. Watch the green diagonal, where both soups hold the same amount.

<figure data-figure="climb"></figure>

A larger volume means more turns, so luck has less chance to beat that lean. These are the answers this code works out for larger volumes:

| Volume | Answer | Short of 1 by |
|---|---|---|
| 1,000 ml | 0.976565 | 0.023435 |
| 4,000 ml | 0.999972 | 0.000028 |
| 4,799 ml | 0.999995 | 0.000005 |

From 4,800 ml up, 1 is close enough, so return it at once. Below that, run the same recursion with the same memory.

The cut-off must not be too low. At 4,000 ml the answer is still 0.000028 short of 1, almost three times the allowed error. Returning 1 there is wrong.

### Why it's correct

Below 4,800 ml, every serving is counted at every pair, so the answer is exact up to rounding. From 4,800 ml up, the true answer lies between 0.999994 and 1, because it never falls as the volume grows. So 1 is within the allowed error.

### Cost

Below the cut-off there are at most 192 units, so the table has at most 193 × 193 boxes. That limit doesn't grow with `n`. Time and space are both O(1).
