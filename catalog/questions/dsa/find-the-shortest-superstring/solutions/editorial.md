## Try every order

The words can share letters, but only with their neighbours in the string. So the answer depends on the order we glue them in, and we don't know the best order.

First we need one number for each pair: how many letters they share when one follows the other. The picture below finds it for the second example. Watch what happens when the two words change places.

<figure data-figure="shared-letters"></figure>

Now fix an order. Glue the words one by one, and let each share as much as it can with the word before. The length is the sum of the words' lengths, minus the letters shared at each join. No string with that order is shorter.

So glue every order and keep the shortest string. The picture below does this for the first example. Watch the pink rows.

<figure data-figure="every-order"></figure>

Every possible answer has some order, so none is missed. But `n` words have `n!` orders, and each takes `n` joins. That is O(n! × n) time and O(n²) space for the shared letters. Twelve words have about 479 million orders.

### Why not glue the best pair first?

It is tempting to glue the two pieces that share the most, again and again. This is called a greedy merge. The picture below runs it on `cca`, `abc` and `aca`.

<figure data-figure="greedy-merge"></figure>

One glue can use up the end or the start that another word needed. So we have to compare whole orders, but without trying each one.

## Bitmask dynamic programming over placed words

Look again at `abcd` and `bcabcd`. Both used the same three words, and both end in `cd`. Suppose a fourth word came next. It could share letters only with `cd`, so it would add the same number of letters to both strings.

**When two strings used the same words and end in the same word, they can be finished in exactly the same ways.** So keep the shorter one and drop the other.

That gives one box for each pair: the set of placed words, and the last word. The box holds the shortest length that reaches it. To add a word, take the length, add the new word's letters, and subtract the letters it shares with the last word.

In the picture below, each step takes one row and adds every word that isn't placed yet. Watch for two strings that land in one box.

<figure data-figure="placed-sets"></figure>

Solving each small case once and building on it is called dynamic programming.

### Get the string back

The table holds lengths, but the question asks for the string. So each box also stores the word that was last before its own word was added. The picture below starts at the best box in the bottom row and follows those words back.

<figure data-figure="walk-back"></figure>

### A set as a number

The code stores a set as a number called a bitmask: bit `i` is 1 when word `i` is placed. Words 0 and 2 make `101` in binary, which is 5.

- `(mask >> nxt) & 1` asks whether a word is placed.
- `mask | (1 << nxt)` adds a word.

Adding a word makes the number larger. So when the loop reaches a set, every way into it has been tried and its lengths are final.

### Where it goes wrong

- **Keeping one string for each set, whatever its last word.** On `second-trap` that returns 11 letters, but 10 is possible. A longer string with a better last word can win later.
- **Mixing up the two directions.** `aaab` then `abbb` shares two letters. The other way round shares none.
- **Starting only from the first word.** Any word can begin the answer, so every word alone needs its own starting box.

### Cost

There are `2^n` sets and `n` last words, and each box tries up to `n` next words. That is O(2^n × n²) time and O(2^n × n) space. Twelve words need at most 590,000 steps.

Finding the shared letters comes first. It compares each pair of words, which are at most 20 letters long, so it adds little.
