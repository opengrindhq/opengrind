## Try every set of cuts

It is easy to check that a piece reads the same both ways. The hard part is choosing where to cut, because a good-looking first piece can spoil the rest.

The obvious plan is to take the longest palindrome off the front, then repeat. On `aaba` that takes `aa`, then `b`, then `a`: two cuts. But `a` then `aba` needs only one.

So don't guess the first piece. Try every palindrome that could come first, and solve what is left the same way. The best plan takes the fewest pieces, and its cuts are one fewer.

Step through the picture on `aaba`. Each box is the place where the rest of the string starts. The number after the arrow is the fewest pieces for that rest. Watch for the orange boxes near the end: 3 and then 2 are solved a second time.

<figure data-figure="first-pieces"></figure>

It is correct, because every valid plan has some first piece, and all of them are tried. But nothing is remembered. In a string of one repeated letter, every set of cuts is valid, and `n` letters have 2^(n-1) of them. That is O(2^n · n) time, with O(n) space for the calls. It is far too slow for 2,000 letters.

## Grow palindromes from each centre

Turn the question round and look at the last piece. Take the string up to letter `r`. Its last piece is a palindrome that ends at `r` and starts at some `l`. The part before it, up to `l - 1`, should itself use the fewest cuts.

So keep one number for each letter: `cuts[r]`, the fewest cuts for the string up to `r`. A last piece from `l` to `r` costs `cuts[l - 1] + 1`. If it starts the string, it costs 0. The smallest cost wins.

### Find every palindrome

Now we need every palindrome, without checking each piece from scratch. Every palindrome has a middle: a letter, or the gap between two letters. Start there and grow outward while the two ends match. The first pair that differs ends the growing, because every longer piece with that middle holds the same pair.

The picture below grows from each middle of `aaba`. Watch the step where the middle is `b`: one comparison turns `b` into `aba`.

<figure data-figure="middles"></figure>

### Lower the cuts as you go

There is no need to store the palindromes. The moment one is found, try it as the last piece.

In the picture below, `cuts[r]` starts at `r`, one cut between every two letters. The blue box is the part before the piece. The purple box is where the piece ends. Watch box 3: the piece `aba` drops it from 3 to 1.

<figure data-figure="last-piece"></figure>

### Why the blue box is always ready

The piece from `l` to `r` reads `cuts[l - 1]`, so that number must be final. Any palindrome ending at `l - 1` has its middle at `l - 1` or further left. The piece itself has its middle at `l` or further right. We take the middles from left to right, so the first kind are all done before the second begins.

The trap is a piece that starts at the first letter. There is no box before it, and no cut either. On `zz` the answer is 0, not 1.

### Cost

There are about `2n` middles, and each grows at most `n` steps. Each step does constant work, so the time is O(n²). Only the `cuts` list is stored, so the space is O(n).

This way of building each prefix's answer from shorter prefixes is dynamic programming.
