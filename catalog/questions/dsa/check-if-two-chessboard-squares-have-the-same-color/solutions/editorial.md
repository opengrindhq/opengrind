## Walk from one square to the other

We get two names, such as `b2` and `d4`. A name says where a square is, but nothing about its color. The one rule we have is about neighbors: two squares that share a side never have the same color.

So use that rule. Stand on the first square and walk to the second, one square at a time. Every move lands on the other color. Start with the answer `true`, because a square matches itself, and flip it at every move.

The picture below walks the first example, across first and then up. Watch the blue and orange take turns.

<figure data-figure="walk"></figure>

This is correct, because each flip follows the rule. The longest walk goes from one corner to the opposite one and takes 14 moves. The board never grows, so that is O(1) time and O(1) space.

It is fast enough. But it needs a loop, and the loop must know when to go left or down. All of that only tells us how many times the color flipped. We can read that from the names.

## Compare the parity of column plus row

Find a number that changes whenever the color does. Count the columns from `a` = 1 to `h` = 8, and add the column number to the row number. A move across changes the column by one. A move up or down changes the row by one. Either way the sum changes by one, so an even sum turns odd and an odd sum turns even.

The picture below makes two moves from `a1`, then fills in the whole board. Watch the color and the sum together.

<figure data-figure="sums-follow"></figure>

So each square's sum gives its color, with no walk. Whether a number is even or odd is called its parity. Two squares have the same color exactly when their sums have the same parity.

The next picture runs the code on the second example.

<figure data-figure="compare"></figure>

### Why it is correct

`a1` is dark, and its sum, 2, is even. Every move flips the color, and every move also flips the parity. Moves across and up reach every square from `a1`. So on the whole board, dark goes with even and light goes with odd.

### An idea that looks right

You could compare the columns and the rows apart: ask for the same parity in both. The picture below tries it on `a1` and `b2`.

<figure data-figure="near-miss"></figure>

The test `diagonal-up` catches it. A diagonal step flips the color twice, once for the column and once for the row. The sum sees both flips together.

Don't compare the sums themselves either. In the first example they are 4 and 8, which are not equal, but both are even.

### Reading the name

Both characters are text, so turn each into a number before adding. For the column, subtract the code of `a` from the letter's code, then add 1.

In JavaScript, a row left as text is joined on, not added: 7 and `8` make 78, not 15. Then the column no longer counts, and the second example comes out `true`.

### Cost

Each square takes one addition and one division, wherever it is. That is O(1) time and O(1) space. The walk is O(1) too, so what we save is the loop.
