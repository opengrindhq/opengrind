## Table of the most digits for each total

The hard part is that a big digit isn't always a good one. It may cost so much that the number ends up short.

The brute force tries every number whose costs add up to the target and keeps the largest. With cheap digits there are far too many. If every digit costs 1 and the target is 20, it tries 9 to the power 20 numbers.

A quicker plan is to paint the biggest digit that fits, again and again. The picture below runs it on costs of 1 for the digits 1 and 2, 3 for the rest, and a target of 5. Watch how many units the first digit uses.

<figure data-figure="greedy"></figure>

On the first example this plan fails in another way. It paints 88, which costs 6, and no digit can spend the last unit.

No digit here is 0, so a longer number is always larger. That splits the question in two. First find the most digits we can paint, then choose which ones.

**The length.** Think of the last digit painted. It spends its own cost and leaves a smaller total. The rest of the number should use as many digits as that smaller total allows. So for each total:

most digits = 1 + the most digits for the total that is left

We try all nine digits as the last one and keep the best. Smaller totals come first, so what we look back at is always ready. The table is a row of boxes, one for each total. Each total is worked out once, however many numbers share it. This is dynamic programming, and since a digit can be used again and again, it is an unbounded knapsack.

Some totals are impossible. In the first example no digit costs 1, so nothing costs exactly 1. Such a total holds -1. Leave it at 0 and it looks like a real total with no digits. `example-3` catches that: 6 is impossible there, but it would get a length of 1.

Step through the picture, which fills one box for each total of the first example.

<figure data-figure="most"></figure>

If the target itself is impossible, return `"0"`.

**The digits.** All the longest numbers have the same length, so the first digit where two of them differ decides. Paint from the left, trying 9 first, then 8, and so on. Paint a digit only if the total it leaves has exactly one digit fewer. Then the number can still reach its full length.

Watch the second step below. An 8 fits, but it leaves the impossible total.

<figure data-figure="rebuild"></figure>

**Why it's correct.** The boxes try every last digit, so no longer number is missed. In each place, every larger digit was tried first and would have made the number shorter or impossible to finish. Two digits may cost the same. Then the larger one is tried first, so it wins: `equal-units` gives 9999.

**The cost.** Each total tries nine digits, and so does each digit painted. There are at most `target` digits, because each costs at least 1. That is O(9 · target) time. The boxes take O(target) space.

Keeping the best number itself as a string in every box also works. But the strings grow to thousands of digits, and copying them makes the time grow with the square of the target.
