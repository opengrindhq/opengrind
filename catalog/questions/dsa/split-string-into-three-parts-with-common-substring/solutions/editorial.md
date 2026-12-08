## Try every split

Cut the string into `a`, `b` and `c`, where `a` is the front piece, `b` the middle piece and `c` the back piece. There are about n squared cuts. For each cut, check the three roles: is `a` inside both `b` and `c`, is `b` inside both `a` and `c`, or is `c` inside both `a` and `b`. A substring check can take up to O(n) work, so this is `O(n^3)` time and `O(n)` space for the pieces. For 100,000 letters there are about 5 billion cuts, far too many.

## Count the letters

Look for one letter that appears three times. Say its copies sit at positions p, q and r, in that order. Cut so that `a` is everything before q, `b` is the letter at q and `c` is everything after q. Then `b` sits inside `a` because of the copy at p, and inside `c` because of the copy at r. So three copies are enough.

The reverse also holds. Any piece that sits inside both others is made of letters that each appear at three separate places: inside the piece itself, inside one of the other pieces, and inside the third piece. So two copies are never enough. The answer is true exactly when some letter appears at least three times.

Walk through `banana`. Read the letters left to right and count them: b 1, a 1, n 1, a 2, n 2, a 3. The third `a` is at position 5, so the answer is true. The cut is `ban`, `a`, `na`.

The method reads each letter once and keeps 26 counts, so it takes `O(n)` time and `O(1)` space.
