## Every order, joined with the largest overlap

Written one after another, the three strings always work. But that wastes letters: where one string ends the way the next begins, those letters can be written once. We have to find the most letters we can save.

We could build every string of length 1, then 2, then 3, and test each one. There are 26 times more strings at each length, so that is hopeless even for ten letters. The answer has to be built from the three strings themselves.

### Joining two strings

Start with two strings, one on the left and one on the right.

- If the left one already contains the right one, there is nothing to add.
- Otherwise, find the largest overlap: the longest end of the left string that is also a start of the right one. Try the biggest size first and stop at the first match. Then add only the letters that are left over.

The picture below joins `dog`, `god` and `ogre` this way, in the order they were given. Watch the lower string slide until the tinted letters match.

<figure data-figure="given-order"></figure>

Each join was as good as it could be, and the result is still too long: `dogodogre` has 9 letters. The order was the problem. With `god` second, the joined string ends in d, and `ogre` can't use that.

### Trying every order

Once the order is fixed, there is nothing left to choose. Each string overlaps the one before it as much as it can. So the only open question is the order, and three strings have just six orders. Trying every order of a list is called trying its permutations.

So join the strings in all six orders and keep the shortest result. The picture below does this on the same three strings.

<figure data-figure="every-order"></figure>

`godogre` wins with 7 letters. It turns up twice, because `god` followed by `ogre` already has `dog` in the middle.

### Equal lengths, and a string in the middle

Two orders can give different strings of the same length. Then the lexicographically smaller one is the answer. In the picture below, watch the green move from `triplant` to `plantrip`.

<figure data-figure="equal-lengths"></figure>

This example also shows why the "already contains" check matters. `an` is in the middle of `plant`, so comparing ends and starts never finds it. Without the check, every order writes `an` a second time, and the best result has 10 letters instead of 8.

### Why nothing is missed

Take any shortest answer and mark where each string starts in it. Suppose none of the three sits inside another. Then the starts give an order. Whatever a string shares with earlier ones lies inside the string just before it. An overlap smaller than the largest would leave extra letters, so this answer is exactly what our joins build for that order.

If one string does sit inside another, it needs no letters of its own. Some order places it right after the string that holds it, and the check skips it there.

So every shortest answer is among the six results. Picking the shortest, then the lexicographically smallest, gives the right one.

### Cost

Let L be the length of the longest string. One join tries at most L overlaps, and comparing each takes up to L letters. That is O(L²) time for a join. There are always twelve joins, two for each order, so the total stays O(L²). The strings we build have at most 3L letters, so the space is O(L).
