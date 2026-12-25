## Decide every pile from the smaller ones

The hard part is that your friend plays well too. A move is only good if your friend can't answer it. With 12 stones there are already hundreds of ways the game can go.

But who wins depends only on how many stones are left, not on how the game got there. So give each pile one answer: does the player about to move win?

Start from the bottom. If you face 0 stones, the other player just took the last one, so you have lost. Every move leaves a smaller pile. If we go up in order, every pile a move can leave is already decided.

- A pile is a **win** if some move leaves a losing pile for the other player.
- It is a **loss** if every move leaves a winning pile.

Step through the picture, which decides the piles up to 12. The arrows point at the piles a move can leave. Watch 4: it is the first pile where every arrow lands on green.

<figure data-figure="smaller-first"></figure>

Storing the answers to smaller cases and building up from them is dynamic programming.

It is correct because each pile reads only finished boxes, and a loss is written only after every move was tried. One slip is easy to make: marking a win when a move leaves a *winning* pile. `example-2` catches it.

Each pile tries at most three moves, so this is O(n) time. The boxes take O(n) space. That is fine for a thousand stones. But `n` can be over two billion, which is far too many boxes.

## Check the remainder after dividing by four

Look at the finished boxes. The losing piles are 4, 8 and 12. A pattern in a few small cases could be luck, so let us see why it holds.

**Whatever you take, your friend can bring the round to four stones.** Take 1 and they take 3. Take 2 and they take 2. Take 3 and they take 1.

The picture below lays out 12 stones, four to a row. Watch who takes the last stone of each row.

<figure data-figure="rounds-of-four"></figure>

So a multiple of four is a loss for the player about to move. Each round leaves a smaller multiple of four, and your friend takes the last stone.

Any other pile has 1, 2 or 3 stones left over. Take exactly those. Now your friend is the one facing full rows. The next picture shows it with 10 stones.

<figure data-figure="extra-first"></figure>

So you win exactly when `n` is not a multiple of four. The code is one check, `n % 4 != 0`.

Three guesses come close:

- "Only odd piles win." From 6 you take 2 and leave 4, so 6 wins too. `six-stones-trap` catches it.
- "Multiples of three lose, since a turn takes up to three." From 3 you take all of them and win. `three-stones-trap` catches it.
- "Only 4 loses." So do 8, 12 and 20. `only-four-trap` catches it.

The remainder is a single operation, so this is O(1) time and O(1) space.
