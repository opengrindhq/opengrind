## List every order of each word

Reordering letters sounds like a job for factorials: three letters have 3 × 2 × 1 = 6 orders. But when a letter repeats, some of those orders spell the same word, and it must count once.

The words never move and never share letters. So we can count each word alone, then multiply the counts.

The simplest way to count one word is to write out every order of its letters and keep the results in a set. The set drops the repeats. The picture below does this for `aab`. Watch the two columns: each orange order spells the same word as the blue one beside it.

<figure data-figure="every-order"></figure>

This is correct, because no order is skipped. But a word of `L` letters has `L!` orders, called its factorial, and each takes `L` steps to write. That is O(L × L!) time for each word, and the set can grow as large. A word of 11 letters already has almost 40 million orders.

## Count each word's rearrangements and multiply

Look at that grid again. Every word appeared the same number of times, because the two `a`s can trade places in any order. So we don't need the list. We can divide 6 by 2.

The same works for any letter. If a letter appears `c` times, its copies can trade places in `c!` ways without changing the word. So start from the factorial of the word's length, and divide by `c!` for each letter.

The picture below does this for `mississippi`, one letter at a time.

<figure data-figure="equal-letters"></figure>

This count is called a multinomial coefficient. It gives one word. For the sentence, every choice for the first word goes with every choice for the second, so the counts multiply.

<figure data-figure="both-words"></figure>

### Dividing when only remainders are kept

Real factorials are huge, so we keep only what is left after dropping whole `10^9 + 7`s. Adding and multiplying still work on remainders. Dividing doesn't: once something has been dropped, the remainder may not divide evenly.

So we multiply by a number that undoes the factorial instead. This is its modular inverse: the two multiplied leave 1. Because `10^9 + 7` is prime, the inverse of `x` is `x` to the power `10^9 + 5`. That is Fermat's little theorem. Repeated squaring works out such a power in about 30 rounds.

We need the inverse of every factorial up to `n`, the sentence's length. One power is enough. Undoing `(i - 1)!` is undoing `i!` and then multiplying `i` back in. The picture fills the lower line this way, from right to left.

<figure data-figure="undo"></figure>

### Why it is correct

Take any one word. The orders that spell it differ only in which copy of each letter stands where. The letters trade separately, so there are exactly as many such orders as all the `c!` multiplied together. Every word is counted that many times, and the divisions remove exactly that.

The near miss is to stop at the factorial. On `s = "aab"` that returns 6, but the answer is 3. The other trap is dividing the remainders. Small words hide it, because nothing has been dropped yet. On twenty `a`s and one `b`, `21!` leaves a smaller remainder than `20!`. Integer division gives 0, but the answer is 21.

### Cost

Building the two lists of factorials takes `n` steps each, plus one power. Each letter is then counted once, and each word divides at most 26 times, once for each letter of the alphabet. That is O(n) time, and O(n) space for the lists.
