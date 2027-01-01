## Make the moves one at a time

One of the two moves makes the string smaller. Yet sometimes we need it to reach the largest string.

Look at what each move does to the zeros. `00` to `10` leaves one zero fewer, but it needs two zeros side by side. `10` to `01` keeps every zero, and steps one of them to the left. So the second move brings zeros together, and the first one uses them up.

That gives a plan. Keep the first zero. Take each later zero in turn, and step it left until it touches the one we keep. Then replace the `00` pair with `10`.

The picture below does this on `101010`, one move on each row. Watch what happens to the kept zero after every green move.

<figure data-figure="apply-the-moves"></figure>

When one zero is left, it has no partner, so nothing can use it up.

The cost is in the blue moves. Each zero steps past every one between it and the kept zero. That run of ones keeps growing. With 100,000 characters alternating between one and zero, there are over a billion moves. That is O(n²) time. The list of characters takes O(n) space.

## Count the zeros and place one

However far a zero had to walk, the result was the same. The kept zero moved exactly one place right.

So we don't need to make the moves. The kept zero starts at the first zero's position. Each zero after that pushes it one place. It ends at `first zero + number of zeros - 1`, and every other character is a one.

The picture below reads the same string once. Watch the orange cell: a one in the input never moves it, and each zero after the first moves it one place right.

<figure data-figure="count-zeros"></figure>

If there is no zero, no move applies, so we return the input.

### Why nothing larger can be reached

Take the first zero's position and add the number of zeros. Now see what one move does to this sum.

- `00` to `10` uses up one zero. The first zero moves at most one place right. So the sum can't grow.
- `10` to `01` keeps the number of zeros. The first zero stays, or steps left. So the sum can't grow either.

No move removes the last zero, so at least one is always left. That means the first zero can never get past `first zero + number of zeros - 1`. Our answer has its first zero exactly there, and only ones after it. So no string we can reach is larger.

### Where it goes wrong

It is tempting to leave the first zero where it is and turn every other zero into a one. On `0011` that gives `0111`, but the answer is `1011`. In a `00` pair it is the left zero that becomes a one.

Another slip is to join only the zeros that already touch. On `10110` no two zeros touch, so that version changes nothing. The answer is `11011`, because the second zero can step left past the ones.

### Cost

One pass finds the first zero and the number of zeros, and building the answer is one more. That is O(n) time. The answer itself takes O(n) space, and beyond it we keep only a few numbers.
