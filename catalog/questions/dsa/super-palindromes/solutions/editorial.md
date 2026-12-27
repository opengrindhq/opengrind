## Try every root

The range can hold numbers of up to 18 digits. Checking each number in it is hopeless. But a super palindrome has a whole square root, and the roots are far fewer: a number of 18 digits has a root of at most 9.

So walk over the roots instead. Start at 1, and square each root while the square is at most `right`. Count the square if it is at least `left` and both the root and the square are palindromes.

The picture below does this for the range 1 to 100. Watch which of the two numbers fails.

<figure data-figure="every-root"></figure>

This is correct, because every super palindrome is the square of some root, and no root is skipped. But for the largest range there are about a billion roots. The time is O(√right), which is too slow. The space is O(1), not counting the text of one number.

## Try only the roots that are palindromes

The walk squares many roots that could never count. The picture below lays out every root for the range 100 to 700.

<figure data-figure="worth-trying"></figure>

More than half of them are crossed out, and the share grows with the numbers. Up to a billion there are only 109,998 palindromes. That is about one number in 9,000.

### List them without searching

We don't test a billion numbers to find those palindromes. We build them. The first half of a palindrome decides the rest, as the picture below shows.

<figure data-figure="build"></figure>

So count a half from 1 to 99,999 and build two palindromes from each, one of even length and one of odd length. Drop any above 10^9.

They don't come out in order. Half 1 gives 11 and 1, then half 2 gives 22 and 2. So sort the list before using it.

### Walk the list

Now square the palindromes from the smallest up. The picture below does it for the range 100 to 700. Watch what happens to a square below the range, and to one above it.

<figure data-figure="walk"></figure>

One case is missing from this example. For the range 100 to 10,000, root 33 gives 1,089. That is inside the range, but it isn't a palindrome, so it isn't counted.

### Why it's correct

Every super palindrome has a palindrome as its root, and the root has at most 9 digits. The list holds all of those, each one once. Squares grow with their roots, so nothing after the first square above `right` can count.

Two slips are easy to make. A square below `left` must be skipped, not end the loop. For the range 100 to 700, ending there returns 0, because the first square is 1. And both ends belong to the range. For 121 to 484, leaving out `left` itself returns 1, but the answer is 2.

The squares reach almost 10^18. That needs 64-bit integers in C++ and Java. In JavaScript a plain number rounds squares this large, so the code uses BigInt.

### Cost

Let P be the number of palindromes up to 10^9, about 110,000. Building them takes O(P) steps, and sorting takes O(P log P). The walk squares each one at most once. So the time is O(P log P), whatever the range. The list takes O(P) space.
