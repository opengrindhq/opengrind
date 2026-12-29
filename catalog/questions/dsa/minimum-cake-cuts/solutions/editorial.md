## Hand the cakes out in order

Cutting every cake into equal slices always works, but it wastes cuts. The hard part is knowing how many cuts we can avoid.

Start with the size of one share. With 4 cakes and 6 people, everyone gets two thirds of a cake. Fractions are awkward, so measure each cake as `people` slices. That makes `cakes × people` slices in all, and each person gets `cakes` of them. The slices only measure. We haven't cut anything yet.

Now hand the slices out in order, cake after cake. Each share is one unbroken run of slices. When it ends inside a cake, we cut there, because the rest goes to the next person. When it ends exactly at a cake's edge, there is nothing to cut.

The picture below does this for the first example. Watch the third person.

<figure data-figure="hand-out"></figure>

After 3 people, exactly 2 cakes are gone. The next person starts on a fresh cake, so everything repeats. Each round like this is a group: some people who use up whole cakes between them. The last share of each group needs no cut.

Besides the cut count, the code keeps one number, `into`: how many slices into a cake the last share ended. It adds `cakes` and takes the remainder by `people`.

This takes one step per person, so the time is O(M) and the space is O(1). With a billion people, that is too slow.

## Count the equal groups

Every person needs one cut, except one person in each group. So the answer is the number of people minus the number of groups.

### Why no other plan does better

Handing out in order is only one plan. Could a cleverer one use fewer cuts? Draw any plan as lines, one line for each piece, from its cake to the person who eats it. The picture below does that for the plan we just made.

<figure data-figure="linked"></figure>

Take any group joined by lines, with `a` cakes and `b` people. Joining `a + b` things takes at least `a + b - 1` lines, so at least that many pieces. The cakes were `a` pieces to begin with, and each cut adds one. So the group needs at least `b - 1` cuts.

That saves one cut per group, so the best plan has the most groups. Each group must share whole cakes evenly, at the same share as everyone else. With shares of two thirds, 1 or 2 people can't use up whole cakes, but 3 people can. So 6 people make at most 2 groups.

### Counting the groups

For any counts, the most groups is the largest number that divides both the cakes and the people. That is their greatest common divisor, or gcd. Here it is 2, so the answer is 6 - 2 = 4.

We don't need to hand anything out to find it. Keep a pair, starting with the two counts. Replace it with the second number and the remainder of the first divided by the second. Watch the orange cells in the picture below: they become the next row b.

<figure data-figure="shrink"></figure>

A number that divides both values also divides what is left over. A number that divides the second value and the remainder also divides the first. So each new pair has the same greatest common divisor. When `b` reaches 0, it is `a`. This is the Euclidean algorithm.

### The slip to avoid

It is tempting to answer `people - 1`, one cut for each person after the first. That is right only when everyone is in one group. With 2 cakes and 2 people it returns 1, but each person takes a whole cake, so the answer is 0.

More cakes than people changes nothing. With 3 cakes and 2 people, there is one group, and one cut is needed.

### Cost

The first step may only swap the two values. After that, each number at least halves every two steps. So the time is O(log M), under 50 steps for a billion people, and the space is O(1).
