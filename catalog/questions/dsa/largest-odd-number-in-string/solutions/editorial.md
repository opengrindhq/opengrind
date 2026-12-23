## Check every piece

A string of 100,000 digits holds about 5 billion pieces, and the odd ones can end anywhere. We need the largest without looking at them all.

First, the slow way. Try every start and every end. Skip a piece whose last digit is even. Compare the others as numbers and keep the largest.

The pieces can be far too long for an ordinary integer, so compare them as text. Drop any leading zeros first. Then the one with more digits is larger, and equal lengths compare digit by digit.

The picture below runs this on `"305682"`. Watch the last three rows: every piece in them is even, and we still read each one.

<figure data-figure="every-piece"></figure>

This is correct, because no piece is skipped. But `n` digits make about n²/2 pieces, and copying and comparing one takes up to O(n) more. That is O(n³) time, with O(n) space for the pieces being compared.

## Cut after the last odd digit

A piece is odd or even by its last digit alone. So all the pieces that end at the same digit are odd together, or even together. One look at that digit settles them all.

The longest pieces end furthest to the right, so read the digits from the right. An even digit rules out every piece that ends there. The first odd digit we meet is the last odd digit in the string. Cut the string right after it and return the front part.

The picture below uses the same grid. Brute force read it a row at a time. Here each digit settles a whole column. Watch what happens to the columns left of the 5.

<figure data-figure="scan"></figure>

Four digits were read, and all 21 pieces are settled.

### Why the front part is the largest

No odd piece ends further right, because every digit there is even. Every other odd piece starts later, ends earlier, or both, so it has fewer digits. The front part doesn't start with `0`, so having more digits makes it the larger number.

Two near-misses break this. Returning only the odd digit gives `"9"` on `"13579"`, but the whole string is odd and much larger. Scanning from the left stops too soon: on `"56439780"` it returns `"5"`, but the answer is `"564397"`.

If the scan finds no odd digit, no piece is odd. On `"2468"` it reads all four digits and returns `""`.

### Cost

The scan reads each digit at most once, so it takes O(n) time. It keeps one position, which is O(1) space. The returned piece itself can be up to `n` digits long.
