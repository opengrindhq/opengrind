## Check every piece from its two ends

Palindromes can start anywhere and have any length, and the same one can turn up at several places. We need all of them, each listed once.

The plain way checks every piece of the string. Compare its two end letters. If they match, step both ends in and compare again. If no pair differs, the piece is a palindrome.

To list each text once, put it in a set, a collection that keeps one copy of each thing. At the end, put the set in dictionary order.

The picture below runs this on the fourth example, `aaba`. The grid has a cell for every piece: its row is the start, its column the end. Watch the letter `a` at 1. It is a palindrome, but the set already has `a`, so nothing is added.

<figure data-figure="every-piece"></figure>

A string of n letters has n(n + 1)/2 pieces, and one walk can take n/2 comparisons. When every letter is the same, no walk stops early. That is O(n³) time.

The walks also repeat work. Checking `aaba` compares the `a` at 1 with the `b` at 2. The piece `ab` makes that same comparison again.

## Expand from centers

Turn the walk round. Take a palindrome and add the same letter at both ends: the result is a palindrome too. So start in the middle and grow outward. Each pair that matches gives a longer palindrome for one comparison. The first pair that differs ends that center, because every longer piece round it holds that pair.

An odd-length palindrome has a letter in the middle. An even-length one has a gap between two letters. That makes n letters and n − 1 gaps, so 2n − 1 centers.

The picture below grows from each center of `aaba` in turn. Watch the gap between 1 and 2. Its two letters differ, so `aaba` is crossed out without a check. Then watch the letter `b` grow into `aba`.

<figure data-figure="centers"></figure>

This is called expanding around centers.

### Why nothing is missed

Every piece has exactly one center. If the piece is a palindrome, every pair on the way out matches, so growing from its center reaches it. The set then takes care of repeats.

### The traps

Growing only from letters misses every even-length palindrome. On `aa` it finds `a` but not `aa`.

A set keeps no dictionary order, so sort at the end. In the picture, `b` is found before `aba`, but `aba` comes first in the answer. The C++ code uses an ordered set, which stays sorted as it grows.

### The cost

The comparisons are few: one for each palindrome found, at most n(n + 1)/2, plus at most one to stop each center. That is O(n²).

But each match is also copied into the set, and a copy can be n letters long. So the worst case is O(n³) letters copied, when all letters are the same. A string with few palindromes copies very little. The ordered set in C++ also compares strings as it inserts, which adds a log n factor.

A string of n letters has at most n different palindromes. Read it one letter at a time: each new letter ends at most one palindrome not seen before, the longest one ending there. A shorter one ending there also sits at the start of that longest one, mirrored, so it was seen already. With up to n letters in each, the set takes O(n²) space.
