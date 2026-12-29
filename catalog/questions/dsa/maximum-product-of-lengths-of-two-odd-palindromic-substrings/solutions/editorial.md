## Grow every centre, then try every cut

There are very many pairs of pieces, and the two pieces limit each other. The longest palindrome may take letters that the other one needs.

Start with one fact. Two pieces that share no letter always have a cut between them. So pick a cut. The best pair for it is the longest palindrome before the cut times the longest one after it, and the two no longer affect each other.

We need those two lengths for every cut. A palindrome of odd length has a middle letter, its centre. Grow outwards from each letter while the two sides match. Every match is one more palindrome, so note its length at the place it ends and at the place it starts. Watch centre 2 in the picture: it notes `bcb` as well as `abcba`.

<figure data-figure="grow-centres"></figure>

Now carry the best lengths along the string. `left` holds the longest piece inside the letters up to each place, and `right` the longest from each place on. Then try every cut.

<figure data-figure="try-cuts"></figure>

The answer, 5, comes from the cut between `abcba` and the last `b`. The pieces `bcb` and `bab` would give 9, but they share a letter, so no cut fits between them.

This is right, because every odd palindrome is noted and every cut is tried. The trap is to note only the longest palindrome of each centre. On `aabaa` the whole string hides the `aba` inside it, and the answer drops from 3 to 1.

Growing one centre can take up to n/2 steps. That is O(n²) time and O(n) space. For 100,000 letters that alternate `a` and `b`, it is about 2.5 billion comparisons.

## Odd palindrome radii, then a sweep from each side

Two jobs are slow: comparing outwards afresh at every centre, and noting every size. Each can be done in one pass.

### Count the palindromes at every centre

The count of a centre is how many odd palindromes have it in the middle. A count of `k` means the longest one covers `k - 1` letters on each side.

Suppose we have already found a long palindrome, and the next centre lies inside it. The long palindrome reads the same backwards. So the letters around the new centre are the letters around its mirror place, flipped, and the mirror's count is already known.

Keep the palindrome found so far that ends furthest right. The picture marks it with a brace. A centre inside it copies the count of its mirror. The copy says nothing about letters past the brace, so it is cut off there, and comparing goes on from that point.

<figure data-figure="mirror-scan"></figure>

This is Manacher's algorithm. Without the cut-off, a copy claims letters nobody compared, and `binary-random` fails. The scan runs twice, on the string and on the string backwards, for the two sides of the cut.

### Find the longest piece ending at each place

A centre that reaches past a place still helps there. Trim its palindrome by the same amount on both sides, and it ends exactly at that place. The further back the centre is, the longer the trimmed piece. So for each end, we want the smallest centre that still reaches it.

Keep the centres in a queue, smallest first. When the front one stops short of the end, drop it. The end only moves right, so that centre can never help again.

<figure data-figure="end-sweep"></figure>

Each entry also keeps the best length from the entry before it. The piece doesn't have to touch the cut.

### Join the two lists

The backwards list counts from the end of the string. After a cut at place `j`, there are `n - 1 - j` letters left, so their best is entry `n - 2 - j` of that list.

<figure data-figure="join-cuts"></figure>

Reading entry `j + 1` instead looks natural and is wrong: on `aaaa` it returns 9, not 3.

### Cost

In the scan, every match past the brace moves its right end forward, and it never moves back. In the sweep, each centre enters the queue once and leaves at most once. So all of it is O(n) time. The lists and the queue take O(n) space.

The product can reach about 2.5 billion, more than a 32-bit integer holds. Use a 64-bit one.
