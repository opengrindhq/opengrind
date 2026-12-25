## Try every move and every reply

A flip can look good and still lose, because the other player answers it. So one flip can't be judged alone. We have to play on to the end.

The end is easy to judge: a player with no pair to flip has lost. Every other position follows from the positions one flip later. If some flip leaves the other player in a losing position, the player to move wins. If no flip does, they lose.

The picture below plays out the first example, `++++`. Watch the boxes turn green or red from the bottom up.

<figure data-figure="every-game"></figure>

Every reply is covered, so the answer is right. But `n` pluses offer up to `n - 1` first flips, then more flips under each of those. The time is at most O(n!). Up to `n / 2` positions are open at once, each a string of `n` characters, so the space is O(n²).

## Remember each position

The same two flips in either order leave the same string. The first search plays that string out twice.

So keep each answer under its position, and read it when the position returns. This is memoization. The picture below runs it on the last example, `++-++`. The blue box is the one that isn't worked out again.

<figure data-figure="remember"></figure>

On 15 pluses this answers 646 positions, where the first search makes 5,969 calls. But the number of positions still grows by up to 1.62 times with each extra character. At 60 pluses that is hopeless. The time is O(n² × 1.62ⁿ) and the space is O(n × 1.62ⁿ).

## Score each block and combine

Both searches treat the string as one big game. It is really several small ones. Call a run of neighbouring pluses a block. No flip can cross a minus, so a flip in one block never changes another.

That means a block can be judged by its length alone, if we find the right number for it.

### The score of one block

A flip inside a block leaves two shorter blocks, one on each side. Combine their scores with XOR, which compares two numbers in binary and keeps the bits that differ. Two equal numbers give 0.

Do that for every pair the block has. The block's score is the smallest number, from 0 up, that no flip reaches.

The picture below scores every length up to 5. Blue and orange are the two parts left by each flip. Watch length 5: each of its flips reaches 1 and none reaches 0, so it scores 0.

<figure data-figure="every-split"></figure>

### The whole string

XOR the scores of all the blocks. The first player wins exactly when the total is not 0. The picture below reads `++-++`.

<figure data-figure="combine"></figure>

### Why it's correct

Think of a total of 0 as the losing side.

- **From 0, every flip leaves a total that isn't 0.** The flipped block's score always changes, because its score is a number none of its flips reaches.
- **From any other total, some flip makes it 0.** A block can always be flipped to any score smaller than its own. In one of the blocks, the score that would bring the total to 0 is a smaller one.

So a player who faces 0 faces it on every later turn. The player who is stuck has only blocks of length 0 and 1, and that total is 0 too.

Take `++++-++`. The scores are 2 and 1, and 2 XOR 1 = 3, so the first player wins. Flipping the first pair leaves `--++-++`, with scores 1 and 1. The other player now faces 0.

Adding the scores instead of using XOR breaks this. For `++-++` it gives 1 + 1 = 2, a win, but the first player loses. This way of scoring a game is known as the Sprague-Grundy theorem.

### Cost

A block of length `n` has `n - 1` pairs, so scoring every length takes O(n²) time. Reading the string adds O(n). The scores take O(n) space.
