## Check every group

Testing one group is easy: add it up and divide by 3. The hard part is how many groups there are.

The simplest way is to test them all. Take every pair of positions and test its sum. Then add each number to the right of the pair, one at a time, and test again. Looking only to the right means each group comes up once.

The picture below does this on the first example, one pair a step. The box for a pair says how many working groups start with it. Watch the total reach 7.

<figure data-figure="every-group"></figure>

It is correct, because no group is skipped. But 100,000 numbers make about 167 trillion groups. That is O(n³) time and O(1) space, which is far too slow. We need to count groups without visiting them.

## Count by residue

The full size of a number doesn't matter here. Cut 7 into threes and 1 is left over. Those full threes can never stop a sum from being a multiple of 3, so only the leftover counts. The picture below adds up the leftovers of a group that works and of one that doesn't.

<figure data-figure="rests"></figure>

The leftover is called the remainder, or residue, and code gets it with `value % 3`. **A sum is a multiple of 3 exactly when its remainders add up to a multiple of 3.**

A remainder can only be 0, 1 or 2. That leaves few mixes, so we can check every one by hand. The picture below adds up all sixteen, then marks the ones that work.

<figure data-figure="mixes"></figure>

Six mixes work: two for pairs and four for triples. So the numbers themselves can go. We only need how many of them leave 0, 1 and 2. The next picture counts them in one pass over the fourth example.

<figure data-figure="sort-out"></figure>

Call the counts `c0`, `c1` and `c2`. Now work out how many groups each mix has:

- **Different remainders:** any number from one row goes with any from the other, so multiply the counts.
- **The same remainder:** the second pick has one fewer choice, and the third has two fewer. This finds each pair in 2 orders and each triple in 6, so divide by 2 or 6.

The picture below fills in the six products and adds them.

<figure data-figure="add-up"></figure>

### Why it's correct

Every group has exactly one mix of remainders. If its mix is one of the six, it is counted there once. If not, its sum is not a multiple of 3. When a row has too few numbers, one factor is 0, so the product is 0 without a special check.

The mixes that are easy to forget are three equal remainders. On `nums = [1, 1, 1]` the only group is all three, with sum 3. Code that counts only the mix 0 + 1 + 2 for triples returns 0, but the answer is 1.

The products get large. With 100,000 equal numbers, one of them is close to 10^15 before the division. Use 64-bit integers in C++ and Java.

### Cost

One pass counts the remainders, and the six products take constant work. That is O(n) time. Only three counts are stored, so it is O(1) space.
