## Try every cut from the front

A string of digits can be cut in many ways, and some pieces are not codes. A long string has far too many cuts to list, so we count them without listing them.

Look at the first piece. It is one digit or two, since no code is longer. One digit works unless it is 0, because no letter has the code 0. Two digits work when they make a number from 10 to 26. A pair below 10 starts with 0, and a pair above 26 is past Z.

After the first piece, what is left is the same question on fewer digits. So `count_from(i)` counts the ways to cut the digits from position `i` to the end. It tries each first piece that is a code, and adds the ways to cut what is left after it. When nothing is left, the cut is finished, and that counts as one way. Digits that start with 0 have no way at all.

The pictures all use the first example, `107226`. Step through the calls below. Each line is the first piece a call took. Watch the two orange boxes: nothing is kept, so the digits from position 5 are cut twice, from scratch. The grey box past the end comes up three times, but it answers 1 at once.

<figure data-figure="calls"></figure>

The count is right, because every first piece is tried in every call. But each call can make two more, so the work grows like 2^n for `n` digits. That is O(2^n) time, and O(n) space for the calls waiting on each other.

## Fill the boxes from the front

The ways to cut the same digits never change, so each count should be worked out once. It is easier from the other end: look at the last piece of a cut, not the first. The picture below sorts the three cuts of `107226` by their last piece.

<figure data-figure="last-piece"></figure>

Take the last piece away, and what is left is a cut of fewer digits. So the ways to cut the first `k` digits add up two counts:

- the ways to cut the first `k - 1` digits, if the last digit alone is a code;
- the ways to cut the first `k - 2` digits, if the last two digits make a code.

A cut has only one last piece, so no cut is counted twice. A code has at most two digits, so no cut is missed.

So fill a row of boxes, one for each number of digits, from the front. The box for no digits holds 1: there is one way to cut nothing. Each new box reads only the two boxes just before it. So the code keeps just two counts: `ways` for the box before, and `before` for the box two back.

Step through the picture below. Each step fills one box from the two before it. Watch the crosses: the lone 0, the pair 07 and the pair 72 are not codes, so they add nothing.

<figure data-figure="two-counts"></figure>

Building each answer from smaller answers already worked out is called dynamic programming. Here the row of boxes shrinks to two numbers.

### Why it's correct

When the loop reaches a digit, the two boxes it reads are final. Adding them covers both kinds of last piece, so the new box is final too, and so on to the end.

Both traps come from the zero. A pair such as 06 is less than 26, but it starts with 0, so it is no code. A check of "at most 26" counts it, and `106` gets two cuts when it has one. The pair check must start at 10. And a lone 0 is never a piece. Letting it stand alone gives `10` two cuts, when only the single piece 10 works.

### Cost

The loop looks at each digit once and does a fixed amount of work there, so it takes O(n) time. It keeps two counts however long the string is, so it uses O(1) space.
