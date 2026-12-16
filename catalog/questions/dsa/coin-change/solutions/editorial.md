## Try every coin first, recursively

The hard part is that no single coin is safe to pick. Taking the biggest coin first can fail. For coins 1, 3 and 4 with amount 6 it pays 4 + 1 + 1. Two 3s are better.

So we try every coin as the first one. After one coin, the same question remains for a smaller amount. The answer is one coin plus the fewest coins for what is left. We keep the smallest over all coins.

A coin larger than what is left is skipped. Nothing left costs no coins. An amount that no branch can finish is impossible.

Step through the picture, which pays 9 with coins 2 and 5. Each step pays one coin from the purple amount and adds it to what the blue amount takes. Crossed-out amounts can't be paid. Watch for the two orange boxes. Both ask how to pay 2, and the second one is worked out from scratch.

<figure data-figure="tries"></figure>

This is correct, because every order of every payment gets tried. It is also the problem. Paying 2 then 5 leaves the same amount as 5 then 2, so the same amounts are solved again and again.

With `n` coins and smallest coin `s`, time is O(n^(amount / s)). Space is O(amount / s) for the call stack.

## Recursion with memoization

What is left to pay is all that matters, not how you got there. So solve each amount once and remember its answer. This is memoization.

Step through the picture. The tree shows the amounts still to pay, and the row below holds one box per amount. Each step pays one coin. The purple amount is the one being paid, and the blue one is what is left. The arrow in the row adds the coin to what the blue box says. A box fills when its amount is solved, and `∞` means it can't be paid.

<figure data-figure="memo"></figure>

Watch for the step where paying 2 from 4 leaves 2 again. Box 2 is already filled, so the 2 gets nothing under it. That is safe, because the fewest coins for 2 doesn't depend on how we got there. Here it saves only one call. With large amounts it saves almost all of them.

Remember impossible amounts too. If only successes are stored, dead ends are explored again, and the work stays exponential.

There are `amount + 1` amounts and each tries every coin once. That is O(amount · n) time and O(amount) space, for `n` coins. The recursion can go 10,000 calls deep with a coin of 1.

## Bottom-up table over amounts

Deep recursion is the next problem. Every amount needs only smaller amounts. So we can fill the boxes from left to right, with no recursion at all.

Start with zero coins for amount 0, and mark every other box as unreachable. For each amount, look back one coin's worth for every coin that fits. Keep the smallest of those, plus one.

Step through the picture. Each step fills one box, shown in purple. An arrow comes in from one coin back, for each coin that fits. Every arrow starts to the left of where it ends, so each box is final before anything reads it. A crossed-out box can't be paid, and it holds 10.

<figure data-figure="order"></figure>

That 10 is the unreachable mark, `amount + 1`. It must be larger than any real answer, and no payment needs more than `amount` coins. Storing -1 breaks the minimum, because -1 wins every comparison. With coins 3 and 5 and amount 11, that gives 1 instead of 3.

Look backwards with `total - coin`, not forwards with `total + coin`. A coin near the 32-bit limit would overflow the addition.

O(amount · n) time and O(amount) space.

## Breadth-first search over remaining amounts

The table fills every amount, even when the answer is only a few coins. We can instead search outward, one coin at a time. Each amount is a point, and paying one coin moves to another.

Every amount one coin away comes first, then every amount two coins away. The first time nothing is left, we have used the fewest coins. An amount already seen is never queued again.

Step through the picture. Each row is one more coin paid, and each column is an amount left. The orange box is an amount reached a second time, so it is not searched again. The green box leaves nothing. Every row above it was finished first, so no payment uses fewer coins.

<figure data-figure="levels"></figure>

Check for an amount of 0 before searching. It needs no coins, and a search that counts a coin first would miss it.

The worst case is still O(amount · n) time and O(amount) space. It can stop early when a few coins are enough. This is the shortest-path view; in an interview, the table is the answer most people expect.
