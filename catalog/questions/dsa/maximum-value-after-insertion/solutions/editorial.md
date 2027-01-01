## Try every spot

The new digit can go in many places, and it isn't clear which one helps most. The plain way is to build the result for every spot and keep the best.

We can't turn the results into ordinary numbers, because they may have 100,000 digits. But all of them have the same length. So the first place where two results differ decides which has the bigger size, and comparing them as text does exactly that. For a positive number we keep the largest text. For a negative number we keep the smallest.

The picture below inserts 4 into `6428`. Watch the blue digit move one place to the right at each step.

<figure data-figure="every-spot"></figure>

It is correct, because no spot is skipped.

### Cost

There are about `n` spots, and each result takes O(n) to build and compare. That is O(n²) time. Two results are kept at once, so the space is O(n). For 100,000 digits we copy about 10 billion characters to choose one spot, so let us look for a way to choose without building.

## Insert before the first worse digit

Look at two rows of that grid that lie next to each other. They differ in only one place. There, one row has the new digit and the other has the digit it was put in front of. So one comparison settles which row is better, and we never need to build them.

Take a positive number first, and read its digits from the left:

- **The digit is bigger than `x`.** Putting `x` in front of it makes that place worse. Move on.
- **The digit equals `x`.** Before it or after it, the number is the same. Move on.
- **The digit is smaller than `x`.** Put `x` here and stop.

The picture below runs this on `6428` again. The grid shows every result so that you can see what each comparison rules out. The code builds only the winning one.

<figure data-figure="one-pass"></figure>

If no digit is smaller than `x`, every spot before a digit is ruled out. Only the spot after the last digit is left, so `x` goes at the end. Inserting 1 into `1234` gives 12341.

Choosing the first good spot, without looking at the rest, is called a greedy choice.

### Why we can stop

At the spot where we stop, the new digit takes the place of a smaller one. Every later spot leaves that smaller digit where it is. Everything before that place is the same in both, so the later spot loses there, whatever follows.

### When the number is negative

Below zero, a smaller size means a larger value: -23841 is larger than -32841. So the test turns round. Skip the minus sign, pass digits that are smaller or equal, and stop at the first digit bigger than `x`.

The picture below inserts 3 into `-2841`.

<figure data-figure="negative"></figure>

Forgetting to turn the test round is the usual mistake. For `-552` and 4 it gives -5542, but -4552 is larger.

### Cost

The pass reads each digit at most once, and the answer is built once. That is O(n) time. The answer itself takes O(n) space.
