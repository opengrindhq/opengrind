## Recount for every cut

Checking one piece is easy. Count its letters and see how many counts are odd. We call those the odd letters. The hard part is that a string of `n` letters has `n - 1` cuts, and any of them may be the one that works.

The simplest way is to try every cut. For each one, count the left piece and the right piece from nothing. Stop at the first cut where neither piece has more than two odd letters.

The picture below runs this on the fourth example. Cut 1 puts one letter on the left, cut 2 puts two, and so on. Watch the grid on the side, which shows what each cut reads.

<figure data-figure="recount"></figure>

It is correct, because no cut is skipped. But each cut reads the whole string again. With 100,000 letters that is about 10 billion reads. The time is O(n²). The space is O(1), for at most 26 counts.

## Prefix parity masks

Two neighbouring cuts are almost the same. Only one letter moves from the right piece to the left. So the work for one cut should help with the next.

We also don't need the counts. We only need to know whether each one is odd or even. So keep one flag per letter: 1 for odd, 0 for even. Reading a letter flips its own flag and leaves the other 25 alone.

First read the whole string this way. The picture below shows a and b flipping on and then off again.

<figure data-figure="flags"></figure>

Now we can get the right piece without reading it. A letter's left count and right count add up to its count in the whole string:

- If the whole and left flags are the same, the right count is even.
- If they differ, the right count is odd.

So walk the cut from left to right. Flip one left flag, then compare the left flags with the whole string's flags. The picture below does this on the same string. Watch the bottom row of flags: it is 1 exactly where the two rows above it differ.

<figure data-figure="compare"></figure>

The number of odd letters on the left can fall as well as rise. The second a brings it from three back to two, and that is the cut that works.

### One number for each row

There are 26 letters, so a row of flags fits in one integer, called a bitmask. The letter a uses the lowest bit, b the next, and so on.

XOR, written `^`, does both jobs. `prefix ^= bit` flips one flag. `total ^ prefix` has a 1 exactly where the two rows differ. Counting the 1 bits gives the number of odd letters.

Whether a count is odd or even is called its parity, and the left piece is a prefix of the string. So this is a prefix XOR of parity masks.

### Four slips that break it

- **Allowing only one odd letter.** That is the rule for rearranging a piece into a palindrome. Here two are allowed. On `abc` the stricter rule returns false, but a and bc are both good.
- **Checking only the whole string.** Four odd letters or fewer are needed, but they are not enough. `abcdeab` has three, and no cut works.
- **Switching left flags on but never off.** Using OR in place of XOR as the cut moves never flips a left flag back to 0. On `abcabd` the second a then changes nothing, and the answer comes out false.
- **Trying an empty piece.** The cut must stop at `n - 1`. On `abcdab` every real cut fails, and the answer is false. A cut at `n` leaves only c and d odd on the left and nothing on the right, so it wrongly returns true.

### Cost

One pass makes the whole string's flags, and one walk tries the cuts. Each step flips one flag and counts the bits of two integers, which is constant work. The time is O(n). The space is O(1), for a few integers.
