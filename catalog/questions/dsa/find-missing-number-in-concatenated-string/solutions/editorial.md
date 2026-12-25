## Count the splits with a table

The digits run together, with nothing to show where one number ends. A piece can have one digit, or as many as six.

The plain way is to try every split. Each gap between two digits either gets a bar or stays closed. The picture below checks every split of `8911`. Watch how early most rows fail.

<figure data-figure="every-split"></figure>

It is correct, but `n` digits have 2ⁿ⁻¹ splits. At 40 digits that is over 500 billion, and this string can have 10,000.

Most of those splits never had a chance. **Once a piece is placed, the next piece can be only two numbers: one more, a plain step, or two more, a skip.** So the rest of the split depends on just three things: where the last piece ends, how long it is, and whether the skip was used. The end and the length give the piece's value. How we got there doesn't matter.

That gives a small question to answer for each piece: in how many ways can the rest of the string finish? The picture below answers it for every piece of `8911`, starting at the right end. Watch which count each row copies.

<figure data-figure="fill-table"></figure>

A split starts with some first piece, and no skip has been used before it. So try each first piece and add up its ways.

<figure data-figure="first-piece"></figure>

Working out each small question once, and building the next answers from it, is called dynamic programming.

### Why nothing is missed

Every split has one first piece, and we try every length up to six. After any piece we look for both numbers that may follow. So every split that counts is found. Two different first pieces give two different splits, so none is counted twice.

Trying only a one-digit first piece misses splits. On `212224`, a first piece of 2 needs 3 or 4 next, and finds 1. The split that counts starts with 21, and leaves out 23.

### Two rules that are easy to forget

A piece longer than one digit can't start with 0. The picture below runs code without that check on `103`.

<figure data-figure="leading-zero"></figure>

The digit 0 alone is fine, so `02` is 0 and 2, and the answer is 1.

A skip is a step of exactly two. The picture below runs code that takes any larger number, on `14`.

<figure data-figure="big-jump"></figure>

A single piece has no step at all, so `5` gives -1. A run with nothing left out, such as `123`, gives -1 too.

### Cost

There are at most six pieces ending at each position. Each looks at up to six lengths for the next piece, with the skip unused and used. That is at most 72 checks for each digit, so the time is O(n). The table keeps a fixed number of counts for each position, so the space is O(n).

The table is not the only fast way. After a given piece, a plain step and a skip can never both fit the same digits. So each first piece leads to at most one split, and a loop could follow it to the end. That is O(n) time as well, with O(1) space. A recursive search needs care, since a split of 10,000 digits can have over 2,700 pieces.
