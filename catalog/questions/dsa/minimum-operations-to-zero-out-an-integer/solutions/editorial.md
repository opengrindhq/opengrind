## Try each move count

Every move offers 61 exponents. The number can also pass zero and come back, so it is hard to tell when a path has failed. Trying every sequence of moves means 61 choices, then 61 more for each of those. Even six moves make about 50 billion sequences.

So don't follow the moves one by one. Suppose we already know there are `count` of them, and ask what they add up to.

<figure data-figure="two-parts"></figure>

Each move brings `num2` along, whichever exponent it picks. So `count` moves always take away `count × num2`. What is left, `rest = num1 - count × num2`, must come from the powers of two alone. The order of the moves no longer matters.

The question is now smaller: can `rest` be written as exactly `count` powers of two?

### Which numbers of powers work

The third example needs 17 from four powers. The picture below makes 17 from as few powers as possible, then from more and more.

<figure data-figure="cuts"></figure>

So every number of powers works, from the count of 1 digits in `rest` up to `rest` itself:

- **No fewer.** Two equal powers join into one bigger power. Keep joining until all are different, and you have the binary form. So it uses the fewest.
- **No more.** Every power is at least 1, so `count` powers add up to at least `count`.
- **Nothing skipped.** One cut adds exactly one power.

The number of 1 digits in a number's binary form is called its popcount, or its number of set bits.

### The walk

Try `count` from 0 up. Work out `rest`, count its 1 digits, and stop at the first `count` with `ones <= count <= rest`. Going up means the first hit is the fewest moves.

In the picture below, watch the dot for the number of moves and the shaded stretch. The answer is the first dot that falls inside.

<figure data-figure="tries"></figure>

### The end that is easy to forget

Most people remember the 1 digits and forget that `rest` is a limit too. The next picture runs that near miss on `num1 = 5`, `num2 = 2`.

<figure data-figure="too-small"></figure>

It accepts two moves with only 1 left to make. Two powers of two can't add up to 1, and the right answer is -1.

### Why 60 tries are enough

If `num2` is 0 or more, `rest` is at most 10^9, which has at most 30 binary digits. Suppose some count above 30 works. Its `rest` is at least that count, so it is above 30. With only 30 moves, `rest` is no smaller, and it has at most 30 ones. So 30 moves work too, and no answer is above 30.

If `num2` is negative, `rest` grows with each move and always stays above `count`. After 36 moves it is at most 37 × 10^9, which has at most 36 binary digits. So 36 moves always work. That is well inside 60, and the answer is never -1.

### Cost

There are at most 61 tries, and each counts the 1 digits of one number of about 36 bits. The work never grows with the input, so this is O(1) time and O(1) space. `count × num2` can pass 32 bits and wrap round to a wrong sign, so work out `rest` in 64 bits.
