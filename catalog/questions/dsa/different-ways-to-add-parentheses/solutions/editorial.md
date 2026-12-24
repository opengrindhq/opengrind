## Split at every operator

Parentheses can go in many places, and it is hard to list the ways without missing one or counting one twice. Longer expressions make it worse: 9 operators can be grouped in 4,862 ways.

So don't place parentheses. Ask which operator runs last. Every way has exactly one last operator, and by the time it runs, each of its sides has become a single number. The picture below shows both choices for `1+2*3`.

<figure data-figure="last-one"></figure>

Each side is a smaller expression, so it has values of its own. Find them the same way. Then join every left value with every right value, using the last operator. A piece with no operator is just a number, and that is where the cutting stops.

The picture below runs this on the first example. Watch the top box: it needs the values of its two sides before it can make its own.

<figure data-figure="every-cut"></figure>

Cutting a problem into separate parts and joining their answers is called divide and conquer.

### Why nothing is missed

Two ways with different last operators are different ways. With the same last operator, a way is one choice for the left side and one for the right. The sides don't affect each other, so every pair is a way of its own, and each is made once.

That is also why equal values stay. On `3+3+3` both ways give 9, so the answer is `[9, 9]`. Removing repeats would lose a way.

Keep the sides in order. `a - b` is not `b - a`, and swapping them turns `9-40` into 31 instead of -31.

### Cost

Call the length `n` and the number of ways `C`. `C` is a Catalan number, the count of ways to group a row of items in pairs, and it grows up to fourfold with each operator. Time is at most O(n · C). The answer alone holds `C` values, so no method that lists them can avoid that growth. Space is O(C) for the lists, and the calls go at most `n` deep.

## Split at every operator and remember each piece

The first method works out the same piece again and again. In `4*2-3*5`, the piece `2-3` is needed inside `2-3*5` and again inside `4*2-3`. With 9 operators it makes 19,683 calls, but there are only 55 different pieces.

A piece's values depend only on its own text, not on what is around it. So work each piece out once and keep its list, under the places where the piece starts and ends. This is called memoization.

The picture below runs it on `4*2-3*5`. Each cell of the grid is one piece. Watch the blue and orange cells: late in the run, whole pieces are read back instead of being worked out again.

<figure data-figure="pieces"></figure>

When a side has two values, both are used. The last cut joins -4 and 5 with the 5 on the right, which makes -20 and 25. The answer has five values, and -20 is in it twice.

Name a piece by its start and end, not by its values. Two pieces can share a value and still be different.

### Cost

There are O(n²) pieces, and each is worked out once. The time bound is still O(n · C), because the whole expression must make all `C` of its values. What goes away is the repeated work below it. The kept lists take O(C) space in all, since the shorter pieces have far fewer values than the whole.
