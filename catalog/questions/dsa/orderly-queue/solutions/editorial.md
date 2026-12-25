## Play the moves

The hard part is seeing which strings the moves can reach. We could follow every move from every string, but `n` letters can have `n!` orders. For 1,000 letters that never ends. So look at what one move can do, first for `k = 1` and then for more.

With `k = 1` there is no choice: the first letter goes to the end. After `n` moves the string is back where it began. So there are at most `n` different strings. Make them all and keep the smallest. The next part draws this.

With `k = 2` there is a choice, and that changes everything. Always send the smaller of the front two. The larger one waits in front while the others go past it.

If a larger letter turns up, it takes over the waiting. So after `n - 1` moves, the largest letter of all is in front. Send it last, and it stands at the end of the string.

The picture below plays this on `cba`. Watch the blue letter wait, and the orange one go to the end.

<figure data-figure="larger-waits"></figure>

A full turn of moves is one round. It is one pass of bubble sort, done with moves the question allows. Each round puts one more letter in its place at the end, so `n - 1` rounds put them all in order.

### Why this gives the smallest string

Moves never change which letters there are. The smallest order of any set of letters is the sorted one, and we have just reached it. When `k` is more than 2, we can still use only the front two. A bigger `k` can't beat sorted, so the answer is the same.

### Cost

There are `n - 1` rounds of `n` moves, and each move builds a new string of `n` letters. That is O(n³) time, and O(n) space for the string. With `k = 1` there is only one round, so it is O(n²) time.

## Rotate or sort

We now know where the moves end when `k` is at least 2: at the sorted letters. So skip the moves and sort the string.

With `k = 1` we still need the smallest of the `n` strings. After `i` moves, the first `i` letters stand behind the rest. That is a rotation of the string, and we can build it with one cut.

The picture below builds each rotation of `cadab`. Watch the last row, which holds the smallest so far.

<figure data-figure="every-turn"></figure>

Two rotations start with `a`, the smallest letter: `adabc` and `abcad`. The second letter decides between them. So it isn't enough to stop at the first `a`. Compare whole strings.

### Why both cases are needed

Sorting looks right for every `k`, but `k = 1` can't change which letter follows which around the string. On `dcbe` with `k = 1`, sorting gives `bcde`, which no move reaches. The answer is `bedc`.

Rotating for every `k` fails the other way. On `cba` with `k = 2`, the smallest rotation is `acb`. Holding letters back reaches `abc`, as the first picture showed.

### Cost

For `k` of at least 2, sorting takes O(n log n) time. For `k = 1` there are `n` rotations, and each takes O(n) to build and compare, so it is O(n²) time. With 1,000 letters that is about a million steps. Both cases use O(n) space for the strings they build.
