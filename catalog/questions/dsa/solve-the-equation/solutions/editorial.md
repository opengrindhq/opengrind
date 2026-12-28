## Total each side, then solve the one line

An equation can be a thousand characters long, with x on both sides in any order. We could try values of x until the sides match. But when no value matches, we never know when to stop. And no number of tries can show that every value works.

So we make the equation shorter first.

### Two totals for each side

There are only two kinds of term. One counts some number of x, and the other is a plain number. **However long a side is, two totals say everything about it: how many x it has, and its plain number.**

The picture below reads the last example, `3x-x=2x+1`. Watch which of the two totals each term changes.

<figure data-figure="two-totals"></figure>

A term keeps the sign in front of it, so `-x` adds −1 to the x total. A bare `x` has no number to read, but it still means one x. That differs from `0x`, which does have a number and adds nothing.

### Take the same amount from both sides

Now each side is short, but x is still on both. Take away as many x as the right side has, from both sides. Then take away the left side's plain number, from both sides. Two equal sides stay equal when both lose the same amount. So the values of x that work are still the same ones.

The picture below does this to the first example, `4x-2=2x+6`. Watch the crossed-out boxes: each time, both sides lose the same.

<figure data-figure="same-from-both"></figure>

In the code, the x left over are `x_coef = left_x - right_x`, and the number they equal is `plain = right_plain - left_plain`. One division gives the answer.

The count can come out negative, and nothing changes. `x+1=3x+9` leaves −2 x equal to 8, so x is 8 ÷ −2 = −4.

### When no x is left

Sometimes every x cancels. Then we can't divide, because the count is 0. Look at the numbers that are left instead.

In the second example they agree.

<figure data-figure="always-equal"></figure>

In the last example they differ.

<figure data-figure="never-equal"></figure>

So check for a count of 0 before dividing. If the number left is also 0, every x works. If it isn't, none does.

### Why it's correct

Each term lands in exactly one total, with its sign, so the totals describe the same equation. Taking the same amount from both sides keeps the same solutions. What remains is one line: some number of x equals a number. If the count isn't 0, only one value fits. If it is 0, the left is always 0, and the two cases above cover the rest.

Two slips are common:

- **Adding the two x totals.** The right side's x must be taken away from the left's. On `8=x`, adding them gives x=-8, and the answer is x=8.
- **Reading a bare `x` as 0.** Then `x=5` looks like 0 = 5, and the code returns `No solution`.

### Cost

Let n be the length of the string. Each character is read a fixed number of times, so this takes O(n) time. The totals are four numbers. Cutting the string into sides and terms copies it, which takes O(n) space.
