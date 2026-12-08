## Play the game move by move

Keep the row as a list. On each turn, find the first piece the current player may remove: an A with A on both sides for Alice, or a B with B on both sides for Bob. Remove it, pass the turn, and repeat. When the player to move finds nothing, that player loses.

Each turn scans the row and each removal shifts the list, so the work is O(n²) time and O(n) space. It is correct, but it is too slow for 100,000 pieces.

## Count the triples of each colour

Look at what one removal does. Alice removes an A whose two neighbours are also A. Those neighbours stay next to each other, so no new B pair appears and no B piece gains a neighbour. A run of `L` A pieces holds `L - 2` places where a piece can be removed. Removing one leaves a run of `L - 1`, which holds one fewer. So each of Alice's moves uses up exactly one of her places, and Bob's moves are the same for B.

That means the whole game comes down to two numbers. Let `a` be the number of places where three A pieces sit in a row, and `b` the number of places where three B pieces sit in a row. Alice moves first. If `a > b`, Bob runs out of moves first and Alice wins. If `a <= b`, Alice runs out first.

The scan looks at each triple once, so the time is O(n) and the space is O(1).

Walk through example 3, `colors = "AAABBB"`. The A triple sits at indices 0 to 2, so `a = 1`. The B triple sits at indices 3 to 5, so `b = 1`. Since `a` is not larger than `b`, the answer is false. Play it out: Alice removes index 1, Bob removes index 4, and Alice has no move left.
