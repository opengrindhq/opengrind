## Move to the multiple of 4, then halve

There are many ways down. A move can be any power of 2, up or down, and nothing on the number says which one is best.

We could search. Try every move from `n`, then every move from those numbers, until one of them is 0. Each number has about 36 moves worth trying, and there can be a few hundred thousand numbers to try them from. That is millions of moves for one answer. We want to pick each move without looking ahead.

### The largest power wastes moves

A natural rule is to take away the largest power of 2 that fits. The picture below runs it on 7. Watch the binary digits.

<figure data-figure="largest-first"></figure>

This rule pays one move for every 1 digit. A run of 1s doesn't need that many. Adding 1 to 7 gives 8, and one more move takes 8 away. That is two moves, not three. So the last digits, not the largest power, tell us what to do.

### Halving is free

Suppose the number is even. Would a move of 1 ever help? The moves of 1 must come in pairs, or the total would be odd. Two in the same direction are one move of 2. Two in opposite directions cancel out. So an even number never needs them.

Then every move is even, and we can halve the number and all its moves together. The count stays the same, as the picture below shows.

<figure data-figure="halving"></figure>

### An odd number has one real choice

An odd number needs a move of 1, up or down. By the pairing above it needs only one. The order of moves doesn't matter, so make that one first.

Which way? Both neighbours are even, so both halve next. The two halves are side by side, so one is even and the other is odd. **The even half never needs more moves than the odd one.** The picture below shows why, starting from 29.

<figure data-figure="never-worse"></figure>

A half is even when the neighbour it came from is a multiple of 4. So at every odd number, move to the neighbour that is a multiple of 4. This is a greedy choice: take the better side now and never go back.

The picture below runs the whole thing on 29. Watch the green numbers. Only those cost a move.

<figure data-figure="walk"></figure>

The run counts three moves. Undo the halvings and they are real moves on 29: take away 1, add 4, take away 32. Taking the largest power each time would need four.

### Where a near-miss fails

Always stepping down looks safe, but it clears the 1 digits one at a time. On `fifteen` it makes four moves, and two are enough. Counting the halvings is the other slip. On `two` it returns 2, and the answer is 1.

### The name for it

Write down the moves this makes, each at its own power of 2. No two neighbouring powers are ever both used, because each move leaves a 0 just above it. This way of writing a number is called its non-adjacent form. The answer is how many powers it uses.

### Cost

A move is always followed by a halving, except the last one, which reaches 0. So the number halves at least every second pass. That is O(log n) time. We keep only the number and the count, so it is O(1) space.
