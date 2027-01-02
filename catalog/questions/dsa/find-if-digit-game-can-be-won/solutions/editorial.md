## Play both games

The question asks whether Alice *can* win, so we have to choose well for her. Luckily she has only two choices: the one-digit numbers or the two-digit numbers.

So play both games. In each one, go through the list and deal every number out. If it is in the group Alice picked, it goes to her total. If not, it goes to Bob's. The answer is `true` when Alice's total is larger in at least one game.

The picture below deals out the first example twice. Blue numbers go to Alice and orange ones to Bob. The rows under each game keep both totals so far, so the last column holds the final ones.

<figure data-figure="both-games"></figure>

This is correct, because there is no third choice to miss. It takes O(n) time and O(1) space, where `n` is the length of the list. But it adds every number twice, and the second game tells us nothing new.

## Compare the two group totals

Look at how the two games end: 24 to 10, then 10 to 24. Changing Alice's choice only swaps the two totals. The numbers in each group stay the same.

So we don't need to play at all. Add up each group once. Alice chooses first, so she takes whichever group is worth more, and Bob is left with the smaller one.

The picture below makes that single pass over the first example. Each number is added to the total of its own group. The choice comes only at the end.

<figure data-figure="two-groups"></figure>

### When she can't win

There is one case left: both groups have the same total. Then Bob always holds exactly as much as Alice, and a tie is not a win. The third example, `[5, 10, 5]`, is such a list.

<figure data-figure="tie"></figure>

So the whole answer is one comparison: `singles != doubles`. If the totals are different, one of them is larger, and Alice takes it. If they are the same, neither choice helps her.

### What to watch for

- **The number 10 has two digits.** The test for one digit is `x < 10`, not `x <= 10`. With `<=`, the list `[9, 1, 10]` puts all 20 in one group and returns `true`. The right answer is `false`, because 9 + 1 ties with 10.
- **Both choices count.** Returning `singles > doubles` forgets that Alice may take the two-digit numbers. On `[2, 3, 60]` it compares 5 with 60 and returns `false`, but taking the 60 wins.
- **An empty group is fine.** In `[1]` there are no two-digit numbers, so Bob's total is 0 and Alice wins.

### Cost

We look at each number once, so this is O(n) time. Only two totals are kept, so it is O(1) space. Every number has to be read, since any of them could make or break a tie, so no method can take fewer steps than that.
