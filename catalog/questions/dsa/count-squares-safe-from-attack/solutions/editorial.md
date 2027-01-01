## Check every square against every piece

A rook on the same row as a square doesn't always attack it. Another piece may stand between them.

The simplest way is to take each empty square and ask every piece: do you attack this one? A knight does if the square is two steps one way and one step to the side. A rook needs the square on its row or column, and a bishop on a diagonal. A queen may have it on any of them. Then walk from the piece towards the square. If another piece comes first, the attack is blocked.

If no piece says yes, count the square.

The picture below does this on a small board. Watch the square to the right of the knight, which the knight hides from the rook.

<figure data-figure="square-by-square"></figure>

This is correct, because no piece is left out. But a board of 1000 by 1000 has a million squares. With 1000 pieces, that is a billion questions. With `p` pieces, the time is O(n² × p), and that is too slow. Remembering which squares hold a piece takes O(n²) space.

## Mark every attacked square

Squares on the same line ask the same piece, and each one repeats much the same walk. So start from the piece instead. One walk outward settles every square on that line.

Keep a second board of marks. For each knight, mark the squares it jumps to, skipping any jump that leaves the board. For each rook, bishop and queen, walk outward along each of its lines. Mark every square you cross, and stop at the edge or at the first piece. A queen walks all eight lines. At the end, count the empty squares with no mark.

The picture below runs this on the fourth example. Watch what stops a line, and what doesn't.

<figure data-figure="every-line"></figure>

Acting out the rules on a grid like this is called simulation.

### Why it's correct

Each walk crosses exactly the squares that piece attacks along that line. Every line of every piece is walked. So a square is marked when some piece attacks it, and a square left blank is safe.

Put all the pieces on the board before the first walk. Otherwise an early walk passes through a piece that hasn't been placed yet.

The common mistake is to let a line run on through a piece. The picture below shows it on the small board from before, the test `rook-behind-knight`.

<figure data-figure="passes-through"></figure>

The opposite mistake is to stop at a square that is already marked. A mark is not a piece. In the fourth example, the knight marks two squares first. The rook's line to the right would stop at one, and a bishop's line at the other. Each then misses a square. That version returns 20, not 18.

### Cost

Setting up the two boards and counting at the end touch each square a few times, which is O(n²). A piece has at most eight lines of fewer than `n` squares each. With `p` pieces, the walks take O(p × n). The total time is O(n² + p × n), a few million steps on the largest board. The two boards take O(n²) space.
