## Try every order of picks

The other player answers every pick you make. So a pick can't be judged by the number alone, only by what it leaves them.

Picking the largest number shows why. Take the pool 1 to 4 with target 7. If the first player picks 4, the second picks 3 and reaches 7.

So ask one question about every position: can the player to move force a win from here? A pick wins in one of two ways:

- It brings the total to the target.
- It leaves the other player in a position they can't win.

One winning pick is enough. If no pick wins, every pick hands the other player a win, so the player to move can't force one.

The question is the same for both players, so one recursive function answers it for whoever moves. The picture below plays out the pool 1 to 4 with target 7. Lower boxes are answered first. Watch the box where only the 1 is gone: every pick from it leads to green, so it is red.

<figure data-figure="every-reply"></figure>

Picking 1 wins. After any reply, the first player reaches 7 with the 4 or the 2. A search over both players' best moves like this is called **minimax**.

It is correct, because a red box has had every pick tried. But a pool of 20 numbers can be picked in 20! orders. That is O(n! · n) time. Each call keeps its own copy of the numbers gone, so the calls waiting on each other take O(n²) space.

### A pool that is too small

Check first that the whole pool can reach the target. If it can't, nobody ever wins, and the answer is `false`.

This check does more than save time. When the pool runs out, the player to move has no pick, so the search says they can't win. It then counts that as a win for the other player. With a pool of just 1 and target 2, the search alone returns `true`.

## Remember the answer for each set of picks

The two orange boxes had the same numbers gone, in a different order. The running total is the sum of the numbers gone, so it was the same too. So were the numbers left to pick.

So the set of numbers gone decides the whole position, and each set needs only one answer. To look a set up quickly, write it as one number.

<figure data-figure="one-number"></figure>

This is a **bitmask**: bit `p` is 1 when the number `p` is gone. In the code, `used & (1 << pick)` asks whether a number is gone, and `used | (1 << pick)` picks it.

Now keep every answer under its set, and look there before searching. This is **memoization**. The picture below uses the same pool with target 9. It reads from left to right, and the boxes on the right are answered first. A blue box is a set that came up before, so nothing is searched after it.

<figure data-figure="remember"></figure>

The numbers add up to 10, enough to pass 9. Still, every first pick leads to a green box, so the first player can't force a win.

### Why the total is not the key

It is tempting to keep answers under the running total. But a total of 3 can mean that 3 is gone, or that 1 and 2 are. Different numbers are left, so the answers can differ. Here one is green and the other red. Keyed by total, this same game returns `true`, but the answer is `false`.

### Cost

There are 2^n sets, and each is worked out at most once, trying up to n picks. That is O(2^n · n) time and O(2^n) space. For 20 numbers it is about 21 million picks at most, where the plain search could face 20! orders.
