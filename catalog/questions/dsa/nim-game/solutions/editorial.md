## Check the remainder after dividing by four

Start with the small piles and mark each one as a win or a loss for the player about to move. A pile of one, two or three is a win: take all of it. A pile of four is a loss: whatever you take, one to three stones remain, and your friend takes all of them.

A pile of five is a win. Take one stone, which leaves four for your friend. The same holds for six and seven: take two or three to leave four.

A pile of eight is a loss. Whatever you take leaves five, six or seven, and your friend can take one, two or three to leave four for you. So the losing piles are the multiples of four, and the rest are wins.

For example, take `n = 10`. Taking two stones leaves eight, a losing pile for your friend, so 10 is a win. Take `n = 12`. Every move leaves nine, ten or eleven, and your friend can always leave eight, so 12 is a loss.

The answer is `n % 4 != 0`. It is one operation, so the time is O(1) and the space is O(1). A table with an entry for every pile up to `n` would be far too large for a pile of two billion stones.
