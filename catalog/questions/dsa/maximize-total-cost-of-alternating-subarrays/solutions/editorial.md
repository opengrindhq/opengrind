## Try every piece

Where you cut decides the signs. Move one cut by one place, and every sign in the piece after it flips. So no element has a fixed sign until the cuts are known.

The simplest way is to try every piece that could come last. Say a piece starts at index `start`. Its total is the best total for everything before `start`, plus its own cost.

So keep `best`, where `best[i]` is the largest total for the first `i` elements. This is dynamic programming: each answer is built from answers to shorter starts of the array.

The picture below runs this on the first example. Each step adds one element to the current piece. Watch the boxes: each one is final before any piece starts from it.

<figure data-figure="every-piece"></figure>

It is correct, because every possible last piece is tried after the best total before it. But 100,000 elements have about 5 billion pieces. That is O(n²) time, and O(n) space for the boxes. We need a way to price all the pieces that end at one place at once.

## Keep the best total for each cut point

### Only two patterns of signs

The signs look different for every start. Put them under each other, and they are not.

<figure data-figure="signs"></figure>

A piece that starts at an even index has the same signs as the top row. One that starts at an odd index has the opposite signs. So one running sum along the top row can price every piece.

Call the place before index `i` cut `i`. Let `alt` be the top row's sum up to a cut. A piece between two cuts then costs the change in `alt`, with the sign flipped if the first cut is odd.

### One number for each cut

Now add the best total before the piece, and group what belongs to its first cut:

- **Even cut:** the total is `alt` at the end, plus (`best` − `alt`) at the cut.
- **Odd cut:** the total is (`best` + `alt`) at the cut, minus `alt` at the end.

The part in brackets is known as soon as we reach the cut. Call it the cut's head start. Every later end uses the head starts of all even cuts in the same way. So the largest one always wins, and the rest can be forgotten. The same goes for the odd cuts.

That leaves two numbers to remember, one for each kind of cut. The picture below fills in one cut at each step. Watch the last one: an odd head start of 18 gives 15, far more than the even one gives.

<figure data-figure="head-starts"></figure>

### Why nothing is missed

Every split has a last piece, and that piece starts at an even cut or an odd one. We compare the best of each kind at every element. Only head starts that can't win are dropped.

The trap is giving each element the sign of its index in the whole array. On `[0, 5]` that makes the 5 a minus, and the result is -5. Cutting before the 5 makes it a plus, and the answer is 5.

The best odd head start must begin far below any real total, because there is no odd cut yet. Begin it at 0, and `[-7]` returns 7 instead of -7.

### Cost

Each element takes a few additions and comparisons, so this is O(n) time. Only four numbers are kept, so it is O(1) space. The total can reach 10¹⁴, so use 64-bit integers in C++ and Java.
