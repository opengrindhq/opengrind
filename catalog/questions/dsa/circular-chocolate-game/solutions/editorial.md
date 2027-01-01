## Simulate every turn

The rules leave no choices, so the game can be played out exactly. What's hard is its length: a circle of full stacks lasts a very long time.

Keep the chocolates left in each stack, where the pointer is, and how many turns have been played. Alice moves when that number is even, Bob when it is odd. If the stack under the pointer is empty, the player to move loses.

The picture below plays `stacks = [3, 2, 2, 4]`. Each step is one turn. The grid beside the circle has one row per lap, which is one trip of the pointer round all the stacks. Watch how each lap visits every stack once.

<figure data-figure="every-turn"></figure>

After nine turns Bob faces an empty stack, so Alice wins.

This is correct because it follows the rules exactly. It takes O(turns played) time. With 100,000 stacks of 10,000 chocolates, that is a billion turns, which is too slow. The copy of the counts takes O(N) space.

## Find the first empty stack

A whole lap takes exactly one chocolate from every stack. So a stack with 2 chocolates feeds the visits of laps 0 and 1, and is found empty in lap 2. A stack's count is the lap in which it is found empty.

The game ends at the earliest of those visits. That is the stack with the fewest chocolates. If several stacks tie, they run out on the same lap, and the pointer meets the one with the lowest position first.

The picture below scans the counts. Grey cells are visits that find a chocolate. Watch the green cell: it is the earliest empty visit found so far.

<figure data-figure="earliest-empty"></figure>

Now count the turns played before that visit. There are `fewest` whole laps of N turns each. Then the pointer passes `first` more stacks in the next lap. So the count is `fewest × N + first`, and no turn has to be played.

<figure data-figure="count-turns"></figure>

An odd count means Bob is to move at the empty stack, so Alice wins. An even count means Alice is to move, so Bob wins.

### Why it's correct

Before lap `fewest`, every stack still has a chocolate at each visit, so nobody can lose. In that lap, the stacks before `first` hold more than `fewest`, so they still have one to give. The pointer then reaches `first`, which is empty.

Two slips come close:

- **Forgetting the whole laps.** The position alone isn't the turn count. For `stacks = [1]` the position is 0, which is even, so this says Bob. But Alice takes the one chocolate and Bob faces the empty stack. Alice wins.
- **Keeping the last of tied stacks.** Comparing with `<=` moves on to the later stack. For `[3, 2, 2, 4]` that gives 2 × 4 + 2 = 10 turns and Bob. The pointer meets stack 1 first, after 9 turns, and Alice wins.

### Cost

One pass finds the fewest and its position, and the rest is one multiplication and one addition. That is O(N) time. Only a few numbers are stored, so it is O(1) space. The turn count can reach a billion, which still fits in a 32-bit integer.
