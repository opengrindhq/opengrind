## Walk outward in four directions

Find the rook. Then, for each of the four directions (up, down, left and right), step one square at a time from the rook. There are three things a square can be:

- An empty square. Keep going.
- A pawn. The rook can take it. Count one and stop walking in this direction.
- A bishop. The rook is blocked. Stop walking in this direction without counting.

The walk also stops at the edge of the board. Each direction counts at most one pawn, because the first piece met either is the capture or blocks the rest of the line.

Walk through example 1. The rook is in the top-left corner. Going right, the squares are empty until the pawn at the far end, so that is one capture. Going down, the squares are empty until the pawn four rows below, which is another capture. Going up and going left the rook meets the edge at once, so nothing counts. The total is 2.

The board has 64 squares, so the four walks touch at most 14 squares around the rook, and the search for the rook touches 64 squares. The time is O(R · C) for an R by C board, which here is a fixed, small amount. The space is O(1).

The mistakes to watch for are counting a bishop as a capture, and walking past a piece to count a pawn behind it. Both come from forgetting that the first piece in a line is the only one that matters.
