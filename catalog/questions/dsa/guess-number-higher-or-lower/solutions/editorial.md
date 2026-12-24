## Try every number in order

The secret can be any number from 1 to `n`, and only a guess tells you anything. The question is which number to guess.

The simplest plan is to guess 1, then 2, then 3, until the reply is 0. The picture below runs it on the first example. Count how many numbers each guess crosses out.

<figure data-figure="in-order"></figure>

This is correct, because every number gets its turn. But a wrong guess rules out only one number. If `n` is two billion and the secret is at the top, it takes two billion guesses. That is O(n) time. It stores only the current guess, so space is O(1).

## Guess the middle of the range

A reply says more than "wrong". It says which side of the guess the secret is on, so the whole other side is ruled out too.

Guessing in order wastes this, because the side it rules out is already empty. The picture below compares two first guesses. For each, look at how many numbers are left after the worse reply.

<figure data-figure="which-guess"></figure>

The middle is the best guess, because neither side can be large. Whichever reply comes, at least half of the numbers are gone.

So keep a range, `lo` to `hi`, of the numbers still possible. It starts as 1 to `n`. Guess its middle, `mid`:

- If the reply is `-1`, the guess is too high. Move `hi` to `mid - 1`.
- If the reply is `1`, the guess is too low. Move `lo` to `mid + 1`.
- If the reply is `0`, return `mid`.

This is binary search. It is usually shown on a sorted list, but here the numbers 1 to `n` are the list, and nothing has to be stored. The picture below runs it on the same example.

<figure data-figure="middle-guess"></figure>

Four guesses are the most that 12 numbers can ever need.

### Why it always finds the secret

A number is ruled out only when a reply shows it can't be the secret. So the secret is always between `lo` and `hi`. Every wrong guess also removes `mid` itself, so the range keeps shrinking. If it shrinks to one number, that number is the secret, and the next guess finds it.

### Four traps

**Leaving out the top number.** The secret can be `n`, so `hi` must start at `n`. The picture below starts it at `n - 1`, on the third example.

<figure data-figure="top-left-out"></figure>

**Mixing up the replies.** A `-1` means the secret is lower than your guess, not that your guess is too low. With the replies swapped, a secret of 1 out of 50 is ruled out by the first guess.

**Moving `lo` onto the guess.** With `lo = mid`, take `n = 2` and a secret of 2. The middle rounds down to 1, the reply is `1`, and `lo` stays at 1. The loop guesses 1 forever.

**Adding two large ends.** In C++ and Java, `lo + hi` can pass the largest 32-bit integer when `n` is near the limit. Write the middle as `lo + (hi - lo) / 2`, which never goes above `hi`. The code here also uses 64-bit `lo` and `hi`.

### Cost

Each wrong guess leaves at most half of the range. Even the largest `n`, about two billion, needs at most 31 guesses. That is O(log n) time. We store only `lo`, `hi`, `mid` and the reply, so space is O(1).
