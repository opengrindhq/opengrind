## Combine the values of the two sides

A player may cut the tree at any node, so the number of ways to play explodes. The tree of order 7 has only 33 nodes, yet cutting it can leave more than 500,000 different trees. Trying every move and every reply is hopeless long before order 100,000.

So we need a way to judge a tree without playing on it.

### Two sides, and nobody wants the top

Deleting the top node loses, so both players cut below it while they can. Whoever makes the last cut below the top wins. The top itself is only what's left for the loser.

A cut on the left never changes the right. So we have two separate games, and each turn is played in one of them.

The picture below plays the tree of order 3. Watch the two counts beside it.

<figure data-figure="small-game"></figure>

Two equal sides are bad for the player to move, because the other player can copy every cut. But sides can balance without looking the same. So we need one number for what a side is worth.

### One number for each tree

Take a chain of nodes hanging below a parent. A cut leaves any shorter chain, or nothing. That is a pile of counters, where a move takes as many as you like. So a chain of 3 is worth 3.

Other shapes get a number the same way. Look at what every cut leaves, and take the smallest number, from 0 up, that no cut reaches. The picture below does this for a tree of order 3. It isn't the whole tree here but a side of a bigger one, so its top may be cut too.

<figure data-figure="every-cut"></figure>

It is worth 4, and its two sides are worth 1 and 2. That is no accident:

- **The two sides together are worth their XOR.** XOR compares two numbers in binary and keeps the digits that differ. Two piles played together act like one pile of that size, and equal piles cancel to 0. This is the game of Nim.
- **The node on top adds 1.** Say the sides' XOR is 3. Cuts in the sides reach 0, 1 and 2, but not 3. With the node still on top, those become 1, 2 and 3. Cutting the node itself gives 0. So 4 is the smallest number missed.

A tree's value is therefore 1 + (left XOR right). Both sides are smaller orders, so we can fill a list from order 0 up.

The picture below does it for order 7. Watch the last step, which stops at the top node and adds nothing for it.

<figure data-figure="values"></figure>

Alice wins exactly when the last XOR isn't 0, which means the two sides are worth different amounts. The theory behind these numbers is called Sprague-Grundy.

### Why it's correct

A tree's value is a number none of its cuts reaches, while some cut reaches each smaller number. Two facts follow.

- **Equal sides never stay equal.** Any cut changes the value of the side it is made in.
- **Different sides can be made equal.** The side worth more has a cut that brings it down to the other's value.

So the player who faces equal sides faces them on every later turn. In the end both sides are empty, and that player has to delete the top node.

### Where it goes wrong

- **Giving order 2 the value 1.** It has two nodes in a chain, so it is worth 2. With 1, `n = 3` looks balanced and returns `false`, but Alice wins.
- **Adding the two sides instead of using XOR.** For `n = 7` the sum is never 0, so the code returns `true`. Alice loses.
- **Forgetting order 1.** There is nothing below the top node, so Alice has to delete it.

### Cost

Each order takes one XOR and one addition, so the time is O(n). The list of values takes O(n) space. Only the last two values are ever read, so two variables would do.

The values also hide a pattern: Alice loses exactly when `n` leaves 1 after dividing by 6. You can see it by printing the answers for small `n`, but in an interview, work out the values first.
