## Try every move and every reply

A deletion can look good and still lose, because the other player answers it. So one move can't be judged alone. We have to play on to the end.

The end is easy to judge: a player with nothing to delete has lost. Every other string is judged from the strings one move later. If a legal deletion leads to a string the player to move wins from, they pick it and win. If none does, they lose.

The picture below plays out `omen`, the fourth example. Watch the boxes fill from the bottom up. Look out for the one place where Alice can still throw the game away.

<figure data-figure="every-game"></figure>

Every reply is covered, so the answer is right. But a string of `n` letters has up to `n(n + 1) / 2` pieces to delete, then more pieces under each of those. That adds up to at most `(n + 1)!` boxes, and each one tries O(n²) pieces, so the time is at most O(n² × (n + 1)!). Up to `n` strings are open at once, so the space is O(n²). With 100,000 letters this has no hope.

## Look for any vowel

Look at the tree again, and count vowels instead of reading letters. Alice's mistake left `n`, with 0 vowels. That is an even number, so Bob deleted everything. When a box with 1 vowel was left, Bob couldn't do that.

**What matters is whether the number of vowels left is odd or even.** This is called its parity. There are three cases at the start:

- **No vowels.** Every piece holds zero vowels, which is even. Alice has no legal move, so she loses.
- **An odd number.** Alice deletes the whole string. Bob has nothing left, so she wins.
- **An even number, two or more.** Alice can't take everything, but she can make any legal move and win a turn later.

The third case is the surprising one. The picture below plays `pear`, which has two vowels. Watch the lower row, which counts the vowels left.

<figure data-figure="count-left"></figure>

### Why Bob can't escape

Alice deletes an odd number from an even one, so an odd number is left. Bob deletes an even number from that, so the number left is still odd. An odd number is never zero. Alice always finds a vowel there, and she may delete everything at once.

This used nothing about `pear` except its even count. So it holds for every first move and every reply.

### The scan

Alice wins in both cases that have a vowel. So we only need to know if there is one. Read the letters, and stop at the first vowel.

<figure data-figure="find-one"></figure>

To answer `false` we must read every letter. The picture below reads `rhythm`, where the `y` is a consonant in this game.

<figure data-figure="find-none"></figure>

A near miss is to say that Alice wins only when the count is odd. That covers taking the whole string and forgets the third case. On `aa` it answers `false`, but Alice deletes one `a`, and Bob may not delete the other.

### Cost

Each letter is read at most once, with constant work, so the time is O(n). Nothing is stored except the current letter, so the space is O(1).
