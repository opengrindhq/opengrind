## Scan the chairs for the first free one

We want one friend's chair, but it depends on everyone who came before them. Who has left by then, and which chairs did they leave?

So act out the party. Sort the friends by arrival time and seat them one at a time. For each chair, keep the time its last friend leaves. A new friend looks at chair 0, then chair 1, and so on. They take the first chair whose leaving time is at or before their arrival. If there is none, they open a new chair at the end. Stop when the friend we were asked about sits down.

The picture below runs this on the third example. Each row is a chair, and a filled box means it is taken. Watch the crosses: each one is a taken chair we looked at and could not use.

<figure data-figure="walk"></figure>

It is correct, because it follows the rule word for word. But every friend starts again from chair 0. If 10,000 friends all overlap, the last one looks past 9,999 taken chairs, and the party takes about 50 million looks.

With `c` chairs in use, that is O(n × c) time, plus O(n log n) for the sort. The space is O(n), for the order and the chairs.

### A shortcut that fails

It is tempting to skip the look and count the seated friends. With 1 friend in the room, take chair 1. The picture below runs that on the second example.

<figure data-figure="count-seated"></figure>

The count says how many chairs are taken, not which ones. We need the numbers of the empty chairs.

## Two heaps: empty chairs and seated friends

An arriving friend never cares about a taken chair. They need two facts: which chairs have been left by now, and which empty chair has the smallest number.

So keep two piles. One holds each seated friend as a leaving time and a chair, with the next to leave in front. The other holds the empty chairs, with the smallest number in front.

For each arrival, look at the front of the seated pile. While its leaving time is at or before the arrival, move that chair to the empty pile. Then take the front of the empty pile. If that pile has nothing in it, open the next new chair.

The picture below seats the same friends. Watch friend 2, who arrives at 5. Chair 2 was left first, but chair 1 has the smaller number.

<figure data-figure="piles"></figure>

A pile that always has its smallest item in front is a min-heap. It adds an item, or removes the front one, in O(log n) steps. The rest of the pile is in no promised order, and we never need it.

### Why it is correct

The front of the seated pile is the earliest leaving time. If that friend is still here, so is everyone else in the pile, and we can stop checking. So the empty pile holds every chair that has been used and left.

New chairs are opened in number order, so every unopened chair has a larger number than any used one. That is why the empty pile comes first, and a new chair only when it has nothing.

"At or before" matters. On `two-friends-tie`, `times = [[1, 2], [2, 3]]`, the second friend arrives as the first leaves. They take chair 0. Waiting for a leaving time strictly before the arrival gives them chair 1.

### Cost

The sort takes O(n log n) time. Each friend joins the seated pile at most once and leaves it at most once. Each chair they leave joins the empty pile once. That is a few heap moves per friend, at O(log n) each, so the total is O(n log n) time. The order and the two heaps hold at most `n` items each, so the space is O(n).
