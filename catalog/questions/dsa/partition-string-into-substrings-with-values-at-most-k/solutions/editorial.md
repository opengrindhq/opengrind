## Cut the longest allowed piece from the left

It's easy to check whether one piece is at most `k`. The hard part is choosing where to cut, because each cut changes where every later piece starts.

The simplest way is to try every plan. Between two neighbouring digits you either cut or don't. A string of `n` digits has `n - 1` such gaps, so there are `2^(n-1)` plans. Twenty digits already give about half a million, and `s` can have 100,000. We need a rule that picks each cut without trying the others.

### Why a later cut is never worse

Take any plan whose pieces are all at most `k`. Slide its first cut to the right, one digit at a time, until one more digit would take the first piece over `k`.

The first piece is still allowed. The second piece only loses digits from its front, and that makes its number smaller. So it is still allowed too. If it loses all its digits, the plan has one piece fewer. Then do the same with the next cut.

The picture below does this to a plan that cuts early. Watch the number of pieces.

<figure data-figure="slide"></figure>

**Sliding a cut to the right never adds a piece.** So any best plan can be turned into the one where each piece is as long as it can be, with no more pieces than before. That is the only plan we need to build.

### Build that plan

Start a piece at the first digit. Adding a digit `d` to a piece worth `value` makes `value * 10 + d`. While that is at most `k`, take the digit. When it isn't, the piece ends, and the next one starts at the digit that didn't fit.

A piece only gets bigger as it gets longer. So the first digit that doesn't fit rules out every longer piece as well.

The picture below runs this on the fourth example, one piece a step. Watch the grid: it holds every piece the string has, and each step settles whole rows of it.

<figure data-figure="walk"></figure>

Taking the best step at each point and never going back is called a greedy method.

### When no cut works

A digit above `k` can't be in any piece, because every piece that holds it is at least as big as the digit. The code notices this when a new piece can't take even its first digit. It then returns `-1`, as the third example shows.

<figure data-figure="blocked"></figure>

This check belongs at the start of every piece, not only the first. On `s = "2345678"` with `k = 7`, the digit that can't fit is the last one. Checking only the first digit gives 7 instead of `-1`.

### Two details in the comparison

A piece may equal `k`, so the test is "at most", not "less than". On `s = "12"` with `k = 12`, the strict test cuts the string in two, but the answer is 1.

The number tried before a cut can have ten digits, up to 9,999,999,999. That doesn't fit in a 32-bit integer, so C++ and Java keep it in a 64-bit one.

### Cost

Each digit is tried once or twice: when it doesn't fit, it is tried again as the start of the next piece. That is O(n) time. We only store the current number, two positions and the count, so the space is O(1).
