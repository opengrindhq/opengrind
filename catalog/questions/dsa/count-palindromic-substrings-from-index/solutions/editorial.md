## Compare each piece from its two ends

Every piece we may count begins at `start`, so only its end is open. The first end to try is the one that gives `min_len` letters. The last is the end of the string.

To test one piece, compare its two end letters, then the next pair in. Stop when a pair differs. If the two sides meet, the piece is a palindrome.

The picture below does this on the first example, where every length is allowed. Watch where the red pair falls in each row.

<figure data-figure="check-ends"></figure>

This is correct, and quick when most pieces fail at their first pair. But a string of 10,000 equal letters never fails. Each row compares every pair again, which comes to 25 million comparisons. That is O(n²) time and O(1) space.

## Find every reach first, then look up each piece

A palindrome is the same on both sides of its middle. Each piece from `start` has a middle of its own. If we knew how far the match reaches around every middle, each piece would take one look.

### Give every piece a middle

`bbb` has a middle letter, but the middle of `bb` falls between two letters. So we put a `#` around every letter: `abbba` becomes `#a#b#b#b#a#`. Now every piece has a middle character.

The radius of an index is how many steps out from it the two sides still match. It is also the number of letters in the longest palindrome around that index, without the separators.

### Reuse what is known

Stepping out from every index afresh is quadratic again on equal letters. So we keep the palindrome found so far that ends furthest right, drawn as a brace.

An index inside the brace has a mirror index on the other side. The brace reads the same both ways, so the two have the same surroundings. That holds only as far as the brace goes. So copy the mirror's radius, cut off at the brace's right end, and compare only letters past that end.

Watch index 5 in the picture. It copies a radius of 1, then steps on past the brace.

<figure data-figure="scan"></figure>

This is Manacher's algorithm. Without the cut, a copied radius can claim letters nobody compared. On `ababb-middle` it counts `abb` as a palindrome.

### Test each piece

Count letters from 0, as the code does. Letter `p` stands at index `2p + 1` of the text. A piece from letter `first` to letter `last` has its middle at index `first + last + 1`.

The piece is a palindrome exactly when the radius there is at least its length. A larger radius is fine: take a letter off each side of a palindrome, and a palindrome is left. A smaller radius means a pair inside the piece differs.

<figure data-figure="lookup"></figure>

The minimum length only decides where the loop over ends begins. Forget it and the test `racecar-long-min` returns 2, because the single `r` is counted too.

### Cost

In the scan, every match moves the brace's right end forward, and that end never moves back. Each index adds at most one failed comparison. So the scan is O(n) time, and each piece after it is constant work. The text and the radii take O(n) space.
