## Try every length from the longest

Start with the longest length that could work, which is one less than the string's length. For that length, cut out every piece, put each one in a set, and stop at the first piece already in the set. If nothing repeats, try the next shorter length. The first length with a repeat gives the answer, because it is the longest.

This is correct, but slow. There are about n lengths, each with up to n pieces, and each piece costs its full length to copy and compare. Time is O(n³) and space is O(n²). For 30,000 letters that is far too much.

## Sort the suffixes

A suffix is the text from some position to the end of the string. If a piece repeats, its two copies start at two positions, and both suffixes begin with that piece. So if all suffixes are sorted, every suffix that begins with that piece sits in one block, and two of them in that block are neighbours sharing the piece.

Sort the starting positions by their suffixes. Then, for each pair of neighbours in that order, measure how many letters they share at the front. The longest shared front is the answer, and it is the text starting at either suffix of that best pair. Measuring the shared front letter by letter, and reusing the count from one neighbour to the next, keeps this step linear.

On `abab`, the suffixes sorted are `ab` (position 2), `abab` (position 0), `b` (position 3) and `bab` (position 1). The shared fronts of the neighbouring pairs are 2, 0 and 1. The best is 2, so the answer is `ab`.

Time is O(n log² n) with comparison sorting, since the suffixes are sorted by doubling their known prefixes. Space is O(n).
