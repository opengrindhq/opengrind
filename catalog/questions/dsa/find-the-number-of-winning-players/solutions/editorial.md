## Read the whole list for each player

Each player has their own bar to clear, and their balls are scattered through the list. A total is not enough either: the balls must share one color.

One player alone is easy to judge. Read every pick and keep the ones that are theirs. Count those by color, in eleven counts for colors 0 to 10. Then take the largest count. If it is more than the player number, they win.

Doing this for every player gives the answer. The picture below runs it on the fourth example. Watch the blue picks: they are the only ones a step uses, yet it reads all nine.

<figure data-figure="recount"></figure>

Player 2 is the one to look at. They took three balls, but only two share a color. Two is not more than 2, so they don't win.

With `n` players and `p` picks, this takes O(n × p) time. The eleven counts are reused, so the space is O(1). At most 10 × 100 = 1,000 reads is fast here. Still, every pick is read `n` times and used once.

## Find each player's largest color count

A ball belongs to one player and has one color. So when we read a pick, we already know the only count it can change. There is no need to wait for that player's turn.

Keep the counts of all the players at once, in a grid with a row for each player and a column for each color. Each pick adds 1 to one cell. One pass over the list fills the grid. This is counting by key, where the key is the player and the color together.

<figure data-figure="deal"></figure>

Now judge the players. A player needs just one color that beats their number, so only the largest count in their row matters. If the largest is not enough, no smaller one is.

The picture below reads the rows of the finished grid. Watch how player 0 and player 2 fall short, each in their own way.

<figure data-figure="judge"></figure>

### Why it's correct

After the pass, each cell holds exactly the balls of one color that one player took. The largest cell in row `i` beats `i` exactly when some color does, which is the rule for winning. Each row is judged once, so no winner is counted twice.

Three slips are common:

- **Using "at least" instead of "more than".** With `n = 3` and the single pick `[1, 0]`, player 1 holds one ball and needs two. The answer is 0, but "at least" lets players 0 and 1 win.
- **Adding up all colors.** In the fourth example, player 2 has three balls in total. Comparing that total with 2 makes them a winner, and the answer comes out as 3 instead of 2.
- **Counting winners during the pass.** Adding a winner each time a cell beats its player number counts some players again. In the first example, player 0 takes two balls of color 2 and is counted twice.

### Cost

The pass takes one step for each pick. Judging reads 11 cells in each of `n` rows. That is O(p + n × 11) time. The grid has 11 cells for each player, so the space is O(n × 11).
