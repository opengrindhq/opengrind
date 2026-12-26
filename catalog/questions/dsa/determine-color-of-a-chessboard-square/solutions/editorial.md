## Column plus row

We are given a name, such as `e4`, and must return a colour. The name says where the square is, but nothing about its colour.

The simplest way is to walk. Start at `a1`, which is black, and move one square at a time to the square we want. Neighbouring squares never share a colour, so flip the colour at every move. The longest walk is 14 moves, to `h8`, so this is already fast. But it needs a loop, only to find out how many times the colour flipped.

There is a number in the name that flips along with the colour. Count the columns from `a` = 1, and add the column number to the row number. A move across changes the column by one, and a move up changes the row by one. Either way, the sum changes by one, so it goes from even to odd or from odd to even.

The picture below walks from `a1` to `e4`. Watch the tint and the sum change together.

<figure data-figure="walk-from-a1"></figure>

So we can skip the walk. Work out the sum from the name: an odd sum is white, and an even sum is black. Testing whether a number is odd or even is called checking its parity.

The next picture runs the code's steps on `e4`.

<figure data-figure="rule-on-e4"></figure>

### Why it is correct

At `a1` the sum is 1 + 1 = 2, which is even, and the square is black. Every move flips the colour, and every move also flips the sum between even and odd. So black always goes with even, and white with odd. Moves across and up reach every square from `a1`, so the rule holds on the whole board.

### Two ideas that look right

The first idea reads only the row, and calls every square on an odd row white. The picture below tries it on row 1.

<figure data-figure="row-alone"></figure>

The test `e1-edge` catches it.

The second idea uses both numbers, but remembers only one kind of white square: an odd column with an even row.

<figure data-figure="half-the-white"></figure>

The test `b1-edge` catches it. A sum is odd when exactly one of its two numbers is odd, and it can be either one.

### Reading the name

Both characters are text, so turn each one into a number before adding. For the column, subtract the code of `a` from the letter's code, then add 1. Without that 1, `a` counts as 0 and every answer is flipped.

In JavaScript, a row left as text is joined instead of added: 5 and `4` make 54, not 9. That is even, so `e4` would come out black.

### Cost

The code reads two characters, adds once and divides once, whatever the square. That is O(1) time, and it keeps only two numbers, so O(1) space. The walk is O(1) too, since the board never grows. What we save is the loop.
