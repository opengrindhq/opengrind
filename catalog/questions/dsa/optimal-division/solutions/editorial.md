## Largest and smallest value of every stretch

The numbers and their order are fixed. Only the brackets can change, but there are many ways to place them. Ten numbers can be bracketed in 4,862 ways.

Whatever the brackets, one division happens last. It cuts the list in two: a first part divided by a second part. The result is largest when the first part is as large as possible and the second as small as possible.

So take every stretch of neighbouring numbers, and keep both its largest and its smallest value. Work out short stretches first. For a longer one, try every place for the last division, and look both parts up.

The picture below runs this on `[5, 4, 2, 10]`. Watch where the blue and orange cells sit: the blue part comes from the grid of largest values, the orange part from the grid of smallest values.

<figure data-figure="every-stretch"></figure>

The answer is found because every bracketing has a last division, and every place for it was tried. Keeping only the largest values would fail. On this list it returns `5/4/(2/10)`, worth 6.25, but the answer is worth 25.

Each value is kept with its text. A second part gets brackets only when it holds a division of its own.

### Cost

There are about n²/2 stretches. Each tries up to n cuts and builds a text of up to n numbers, so the time is O(n³). The texts take O(n³) space. That is fine for ten numbers. But look at the answers: they all have the same shape.

## First number on top, the rest in one bracket

Every bracketing is one big fraction. Each number ends up above the line, where it multiplies, or below it, where it divides. All the numbers are at least 2, so we want as many above as we can.

Two numbers have no choice. The first is always above. The second is always below, because the first slash divides by it, or by a group that starts with it.

The others can all go above, with one bracket. The picture below shows why. Look at the bracket alone, then at what dividing by it does.

<figure data-figure="flip"></figure>

Dividing by a fraction turns it over. So **every number that divides inside the bracket multiplies the final value**. Put everything after the first number in one bracket, and only the second number is left below.

The picture below writes the answer for a longer list, `[6, 3, 2, 5, 2]`. Watch which side of the line each number lands on.

<figure data-figure="write-the-answer"></figure>

The value is 6 × 2 × 5 × 2 / 3 = 40. With no brackets it would be only 0.1.

### Why nothing beats it

Move any later number below the line and the value drops, since it then divides where it used to multiply. The first two numbers can't move at all. So this is the largest value, and only this expression reaches it.

This is a greedy choice: each number takes its best side, and one bracket gives all of them that side at once.

### Short lists

A bracket around one number changes nothing, so the question wants it left out. For `[3, 7]` the answer is `3/7`, not `3/(7)`. A list of one number is returned alone.

### Cost

We write each number once, so the time is O(n). The answer itself takes O(n) space.
