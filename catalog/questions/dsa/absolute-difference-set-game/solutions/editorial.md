## Count the finished set

Each turn can offer many moves, and every move opens new ones. Trying every way to play seems to be the only safe plan. But if ten moves are open, there are already millions of orders to try them in.

So look at how much the choices matter. The picture below plays two games from 4, 8 and 10. Watch which cells are tinted at the end.

<figure data-figure="same-end"></figure>

The players chose differently, and both games ended on the same set after the same number of moves. Call the set with no move left the finished set. **If the finished set is always the same, so is the number of moves.** Each move adds exactly one number, and none is ever removed. Nobody can play well or badly.

We could now play any one game and count its moves. That is still too slow. The numbers go up to a billion, so a game can last almost a billion moves. We need the size of the finished set without playing.

### Why the end is fixed

When no move is left, every difference between two numbers in the set is in the set too. The picture below uses only that. It subtracts the smallest number again and again.

<figure data-figure="finished-set"></figure>

So the finished set is every multiple of one number, `g`, up to the largest value given. And `g` is the greatest common divisor (gcd) of the given values, the largest number that divides them all. Both `g` and the largest value are known before the first move.

That gives the count. Call the largest value `biggest`. There are `biggest / g` multiples, and `n` of them were given. The rest are the moves:

`moves = biggest / g - n`

Alice makes moves 1, 3, 5 and so on. If the number of moves is odd, she makes the last one and Bob is stuck. If it is even, Bob wins. Zero is even: in `[1, 2, 3]` Alice has no first move, so Bob wins.

The picture below finds `g` for `[4, 6, 10]`, one value at a time. Watch the green cells when 6 arrives.

<figure data-figure="count-moves"></figure>

### Where it goes wrong

**Leaving out the gcd.** `biggest - n` is right only when every number up to the largest gets added. The picture below shows it fail.

<figure data-figure="forget-gcd"></figure>

**Using the smallest given value as `g`.** In `[4, 6, 10]` the smallest value is 4, but a move adds 2. The wrong `g` can give the wrong winner, and `scaled-large` catches it.

**Counting only the differences you see at the start.** `[4, 6, 10]` offers just one new difference, 2. Adding it makes 8 possible, so there are two moves, not one.

**Taking the last value as the largest.** The values come in any order. In `[12, 18, 30, 6]` the largest is third. The shuffled test `random-large` catches this.

### Cost

One pass finds the gcd and the largest value. Finding the gcd of two numbers takes a few divisions, at most about log M, where M is the largest value. So the time is O(n log M). We keep only a few numbers, so the space is O(1).
