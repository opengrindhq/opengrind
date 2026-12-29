## Move the money in order

Every black house needs a white one, and there are many ways to pair them. The cheap choice for one house can be a bad choice for the row.

The tempting rule is to send each amount to the nearest house with room. On `houses = [5, -3, -2, 4, -4]`, house 2 then takes half the room of house 3. House 4 needed that room, and must send 2 units all the way to house 0. The cost is 15, but the best is 11.

Look at two moves that pass each other: one goes right and one goes left over the same gap. If they trade destinations, neither has to cross that gap any more, so the cost goes down. **So in a best plan, no two moves pass each other.**

Two moves that cross the same gap the same way can trade destinations for free: together they cover the same distance. So we may always pair in order. The leftmost black money takes the leftmost room, and so on along the row. An amount may be split between houses.

The picture below runs this on `houses = [1, -4, 5, 0, -2]`. Watch the gaps between the houses: a move writes its units in every gap it crosses.

<figure data-figure="moves"></figure>

Each move empties a black house or fills a white one, so there are at most `n` moves. That is O(n) time. The copy that tracks what is left takes O(n) space.

## Sum the running balance over the gaps

The last step showed a second way to count. The distance of a move is the number of gaps it crosses. So the total cost is also **the number of units crossing each gap, added over all gaps**.

Now take one gap on its own. It is the only way between the houses on its left and the houses on its right. Add up the houses on its left:

- Below zero, there is more black money than room. The extra must leave across the gap.
- Above zero, there is room left over. All room is filled in the end, so that much must come in across the gap.
- At zero, the left side fits together and nothing has to cross.

Either way, the number that must cross is the size of that sum, without its sign. We never have to say which unit goes where.

Moving on by one house adds one number to the sum, so a single pass finds every gap's count. This sum of everything so far is called a **prefix sum**. The picture below walks the same houses.

<figure data-figure="walk"></figure>

House 2 takes money from both sides. The sum handles it without a special case: it goes from -3 to 2, so 3 units come in from the left and 2 from the right.

### Why it's correct

No plan can do better, because each gap's count is forced by the houses on its left. And the plan from the first part reaches it: no two of its moves pass each other, so each gap is crossed one way only, by exactly that count.

### The traps

**Keeping the sign.** The sum's sign only says which way the money goes. Both ways cost the same. The picture below adds the sums as they are, on `houses = [3, -3, -3, 3]`.

<figure data-figure="signed"></figure>

**Skipping empty houses.** A house with 0 doesn't change the sum, but the money still pays for the gap after it. On `houses = [4, 0, -4]`, leaving out the empty house gives 4 instead of 8.

**A total that is too small a type.** With 50,000 full white houses followed by 50,000 full black ones, the cost is 25 trillion. In C++ and Java, keep the total in a 64-bit integer.

### Cost

One pass with two additions per house is O(n) time. Only the sum and the total are kept, so it is O(1) space.
