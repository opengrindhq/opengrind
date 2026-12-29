## Build a new list each round

Each round is simple. The hard part is keeping the bookkeeping right, because two things change at once. The list shrinks from round to round, and the rule switches from pair to pair.

Start with one round. Pair `i` is made of the numbers at positions `2 * i` and `2 * i + 1`. If `i` is even, keep the smaller one. If `i` is odd, keep the larger one. Add what you kept to a new list.

When the pairs run out, the new list becomes the current one. Repeat until it holds one number.

The picture below plays `[5, 1, 4, 2, 9, 7, 6, 3]`. Watch the colour change from pair to pair inside a round. Watch the pair number go back to 0 when a new round begins.

<figure data-figure="new-list"></figure>

### Why it's correct

The code does exactly what the rules say, one pair at a time. Following a process step by step like this is called simulation. Each round halves the list. Since the length is a power of 2, every round has an even count until one number remains.

The usual slip is to switch the rule once per round, instead of once per pair. On `[4, 9, 6, 7]` that slip keeps 4 and 6, then takes the larger and returns 6. The right first round keeps 4 and 7, and the answer is 4.

### Cost

Every pair replaces two numbers with one, so it removes exactly one number. Going from `n` numbers to one takes `n - 1` pairs. That is O(n) time, even though there are several rounds.

The first new list holds `n / 2` numbers, so the extra space is O(n).

## Reuse the same list

The new list is the only thing that costs space. Could the kept numbers go back into the list they came from?

They can, if we never write over a number we still need. Pair `i` stores its number in slot `i`, and reads slots `2 * i` and `2 * i + 1`. The pairs after it read only slots further right. So by the time slot `i` is written, its old number has already been read.

The picture below plays the same eight numbers in one row. Watch the green slots grow from the left. The brace moves two slots at a time, so the green part never reaches an unread number.

<figure data-figure="same-list"></figure>

After a round, only the green slots count. Halve the number of pairs and start again from slot 0. The numbers further right are old, and no later round reads them.

### Why it's correct

Each pair sees the same two numbers it would have seen with a separate list. It keeps the same one, so every round ends with the same list as before.

The order matters. Go from right to left on the same eight numbers, and pair 3 writes 6 into slot 3. Pair 2 then writes 7 into slot 2. Pair 1 has not read slots 2 and 3 yet, so the 4 and 2 there are lost. It now keeps 7 instead of 4, and the game ends on 5 instead of 1.

For `i = 0`, slot 0 is one of the two slots being read. The code reads both numbers before it stores one, so this is safe too.

### Cost

There are still `n - 1` pairs, so the time is O(n). Only a few variables are added, so the extra space is O(1). The price is that the caller's list is changed. If the caller still needs it, the first approach is the better choice.
