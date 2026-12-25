## Cut each time the difference returns to zero

It's easy to check that one piece is balanced. The doubt is about where to cut: could an early cut spoil the pieces after it?

A plain way to start is to grow a piece letter by letter. After each letter, count its `L` and `R` again, and cut when they match. That works, but a long piece is reread for every letter it gains. With no early cut, that is O(n²) time.

We don't need to reread. Keep one number, `difference`: add 1 for each `L` and subtract 1 for each `R`. It is zero exactly when the letters read so far hold as many `L` as `R`. So each time it returns to zero, a balanced piece has just ended.

The picture below walks the fourth example, `LRRRLLLR`. The marks above the letters show how far `difference` stands from zero. Watch for the green ones: each is a cut.

<figure data-figure="walk"></figure>

The number goes below zero in the second piece, and that is fine. A piece may start with either letter, and end on either.

### Why it gives the most pieces

Take any split where every piece is balanced. Every cut in it has only whole balanced pieces before it, so `difference` is zero there. That means a cut can only go at a zero.

We cut at every zero, so no split can have more cuts than ours. Each of our pieces runs from one zero to the next, so each is balanced. The picture below compares our split with two others.

<figure data-figure="other-plans"></figure>

This also settles the doubt about cutting early. The whole string is balanced and so is the piece we cut off, so what's left is balanced too. Taking the first good cut each time and never going back is called a greedy approach.

### Two near misses

Counting the places where the letter changes looks close. On `LRLR` it returns 3, but the string has only 2 pieces.

Counting a zero only when the letter is `R` misses every piece that ends on `L`. On `RLLR` it returns 1, and the answer is 2.

### Cost

Each letter is read once, with one addition and one comparison, so this is O(n) time. Beyond the string, we keep two numbers, so it is O(1) space.
