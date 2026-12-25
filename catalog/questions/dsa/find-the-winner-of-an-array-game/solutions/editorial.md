## Play every round

The rules are easy to follow by hand. What's hard is the size of `k`: it can be a billion, and we can't play a billion rounds.

Start by doing what the rules say. Keep the numbers in a line. Compare the first two, move the smaller one to the end, and count how many rounds in a row the front number has won. Call the number at the front the champion, and the one it meets the challenger.

The picture below plays `[6, 2, 8, 1, 11, 4]` with `k = 3`. Watch the bottom row, which keeps the list as it was given.

<figure data-figure="rounds"></figure>

The line keeps changing. But until everyone has played, the challengers come in the order of the original list. That is because every loser joins behind the numbers that haven't played yet.

A huge `k` is not a problem either. A number with `n` wins in a row has beaten every other number, so it is the largest and the code can stop. That takes fewer than `2n` rounds.

Each round removes a number near the front of an array, and everything behind it moves up. That is O(n) work a round, so O(n²) time in all, and O(n) space for the line. A double-ended queue, which removes from the front in constant time, would bring the time down to O(n). It would still store every number.

## Keep the champion and its streak

A number that has lost once can never win again. It lost to a champion, and later champions are only larger. So the end of the line never matters, and there is no need to move anyone there.

Walk through the list once and keep two things: the champion and its streak.

- If the champion wins, add 1 to its streak.
- If the challenger wins, it becomes the champion with a streak of 1.

The picture below runs this on the same list. Compare its last step with the rounds above.

<figure data-figure="walk"></figure>

Here the list ends before anyone has 3 wins. But by then every other number has lost, so the champion is the largest one. It wins every round that follows, and it reaches `k` however large `k` is.

That doesn't mean the answer is always the largest number. With a small `k`, the game can end before the largest number plays. The picture below shows `[5, 3, 7, 2, 9]` with `k = 2`.

<figure data-figure="early-stop"></figure>

### Why it's correct

Up to the end of the list, the walk plays the same rounds as the real game, in the same order. So a streak that reaches `k` there is the real winner. After that, the largest number is at the front and never loses.

The streak is where near-misses go wrong. A new champion has just won a round, so it starts at 1, not 0. On `[8, 4, 12, 6, 16, 2, 20, 1]` with `k = 2`, starting at 0 returns 20, but the answer is 12. The first number is different: it hasn't played, so it starts at 0.

### Cost

Each number is read at most once, with constant work, so this is O(n) time. The value of `k` makes no difference. Only the champion and its streak are kept, so it is O(1) space.
