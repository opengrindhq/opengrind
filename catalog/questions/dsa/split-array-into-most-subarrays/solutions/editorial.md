## Close each piece when its AND reaches zero

A list of `n` numbers can be cut in 2^(n-1) ways. Trying them all is hopeless at 100,000 numbers. The two goals also seem to pull apart: the smallest total, and the most pieces.

### How small can the total get?

The bitwise AND of a piece keeps a bit only if every number in the piece has it. So adding a number can turn bits off, but never on.

Start with the whole list as one piece. Suppose its AND isn't zero. Then some bit is on in every number, and every piece you could cut has that bit too.

The picture below runs the second example. Watch the tints: each follows a bit until a number doesn't have it. One tint reaches the end.

<figure data-figure="shared-bit"></figure>

So every piece scores at least the AND of the whole list. If that AND is above zero, each extra piece adds to the total. The answer is one piece.

If the AND of the whole list is zero, the smallest total is zero. Scores are never negative, so **every** piece must score zero. The question becomes: how many pieces that score zero can we fit?

### Where should a piece end?

A piece at zero stays at zero, whatever joins it. So once a piece reaches zero, making it longer gains nothing.

The picture below starts from a cut that totals zero. Then it ends the first piece sooner.

<figure data-figure="end-sooner"></figure>

The spare number moves to the next piece, which still scores zero. So ending a piece at the first zero never loses a piece, and it can make room for another.

That gives one walk from left to right. Keep the AND of the open piece. When it reaches zero, count the piece and start a new one. Taking the best local step each time, as here, is called a greedy algorithm.

The picture below runs it on the fourth example. A piece closes when its last tint ends.

<figure data-figure="walk"></figure>

A new piece starts with `current = -1`, which has every bit on. ANDing it with `x` gives `x`, so the first number needs no special case.

### Why it's correct

Take any cut whose pieces all score zero. End its first piece at the first zero, as the walk does, and pass the spare numbers on. The count stays the same, and every piece still scores zero. Do the same for the second piece, then the third. So the walk finds at least as many pieces as any cut.

The trap is the tail. The walk may end with a piece that hasn't reached zero. Counting it adds its score to the total. It joins the last closed piece instead, which stays at zero. On `nums = [1, 0, 3]`, counting the tail gives 2 pieces with a total of 3. The answer is 1.

If no piece ever closed, the AND of the whole list isn't zero, and the answer is one piece. That is why the code returns `max(count, 1)`.

### Cost

Each number takes one AND and one comparison, so this is O(n) time. The code stores only the open piece's AND and the count, so it is O(1) space.
