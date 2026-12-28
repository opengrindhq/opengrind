## Grow from [1] by odd and even copies

A bad number can hide anywhere. Its two partners may stand far to its left and far to its right, so checking neighbours isn't enough.

The simplest way is to try every order and check each one. But 10 numbers already have 3,628,800 orders, and `n` goes up to 1,000. We need to build a good list directly.

### Keep odd and even apart

A number breaks the rule only when it is halfway between two others. So ask which pairs have a whole number halfway between them.

Take one odd and one even number. Their sum is odd, so half of it is never whole. The grid below shows this for the numbers 1 to 6.

<figure data-figure="halves"></figure>

So put all the odd numbers on the left and all the even numbers on the right. A pair with one end in each block can never cause trouble. Only a pair inside one block can.

### Order inside a block matters

It is tempting to write each block in increasing order and stop. The picture below does that for `n = 6`.

<figure data-figure="sorted-blocks"></figure>

Splitting was right, but each block needs a good order too. The odd block is a smaller version of the same problem, and so is the even block.

### Copy a good list

Suppose we already have a good list. Turn each value `x` into `2x - 1` and we get only odd numbers, in the same order. Turn each `x` into `2x` and we get only even numbers.

Both copies are still good. The picture below follows three numbers from a good list into each copy.

<figure data-figure="copies"></figure>

Doubling stretches every distance to twice its size. Subtracting 1 slides all the numbers together. Neither can move a number onto a halfway point it wasn't on before.

### Grow the list

Start from `[1]`. In each round, make the odd copy and the even copy, and join them. Leave out anything above `n`. Stop when the list has `n` numbers.

The picture below runs this for `n = 6`. Watch the last step, where 7 and 8 are too big.

<figure data-figure="grow"></figure>

This is divide and conquer built from the small end. Each good list is made from one about half its size.

### Why it is correct

- **Every number appears once.** If the list holds 1 to `m`, the odd copy holds 1, 3, 5 and so on up to `2m - 1`. The even copy fills the gaps, up to `2m`.
- **No number is halfway.** An odd and even pair has no whole number halfway. Two numbers in the same block have only that block between them, and the block is good.
- **Leaving numbers out is safe.** The ones that stay keep their order, so no new trio appears.

Leave out by value, not by position. Joining the copies for `n = 6` gives 1, 5, 3, 7, 2, 6, 4, 8. Keeping the first six of those would keep 7 and lose 4.

### Cost

The list doubles each round, so the rounds write 2, 4, 8 numbers and so on. The last round writes fewer than `2n`, and all the rounds before it add up to less than that. So the total is under `4n`, which is O(n) time. The copies take O(n) space.
