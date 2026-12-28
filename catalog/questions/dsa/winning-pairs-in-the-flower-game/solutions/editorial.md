## Play the game on every position

Ana and Ben can pick sides in many different orders. Even a small field has a lot of possible games, and there are up to 10 billion pairs to judge.

But who wins from here on depends only on the flowers left on each side. How the game got there doesn't matter. So give each position one answer: does the player about to move win?

Start from the empty field. If no flowers are left, the other player has just taken the last one, so the player about to move has lost. From there, go up:

- A position is a **win** if some move leaves the other player in a losing one.
- It is a **loss** if every move leaves the other player in a winning one.

A move takes one flower, so it leads to a smaller position. If we fill the smaller ones first, each answer reads only finished boxes.

The picture below does this for the first example. Watch which numbers turn green.

<figure data-figure="every-position"></figure>

Storing the answers to smaller cases and building up from them is dynamic programming. It is correct because every move from a position is checked against a finished box.

Count only the wins with at least one flower on each side. The boxes with an empty side are there to help. Counting them too gives 5 on `example-1`, where the answer is 2.

There are `(n + 1) × (m + 1)` boxes, each with constant work. That is O(n × m) time and O(n × m) space. With both limits at 100,000 it is 10 billion boxes, which is far too many.

## Count the pairs with an odd total

Look at the finished boxes again. The green ones hold 1, 3 and 5. The red ones hold 0, 2 and 4. A pattern in a few boxes could be luck, so let us see why it holds.

**Every turn takes exactly one flower, so the number of turns is fixed before the game starts.** The picture below plays two games on the same field. Watch the last turn.

<figure data-figure="last-turn"></figure>

Ana has turns 1, 3, 5 and so on. So she takes the last flower exactly when the total `x + y` is odd. Neither player's choices can change that. An argument like this, about odd and even alone, is called a parity argument.

Now the game is gone, and only counting is left. A total is odd when one side is odd and the other is even. The picture below lists the odd values first, so those pairs form two solid blocks.

<figure data-figure="grouped"></figure>

From 1 to `n` there are `(n + 1) // 2` odd values and `n // 2` even ones, where `//` divides and rounds down. The same goes for `m`. Multiply odd by even both ways, and add.

### Why nothing is missed

Every `x` is odd or even, and so is every `y`. So each pair falls in exactly one of four blocks. The two we count hold every odd total, and the other two hold none.

### Close misses

- **Counting even totals.** It looks right on `example-1`, where both kinds have 2 pairs. On `one-by-three` it returns 2, but only one pair counts.
- **Using `n // 2` for the odd values too.** From 1 to 1 there is one odd value, not zero. On `example-3` this returns 0 instead of 1.
- **Multiplying in 32 bits.** The answer can reach 5 billion, which `corner` checks. In C++ and Java, make the counts 64-bit before you multiply.

### Cost

Four divisions, two products and one sum. That is O(1) time and O(1) space, whatever the limits.
