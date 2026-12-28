## Peel off the tallest, one person at a time

Finding one order that fits is not enough. We have to show that no other order fits too.

The simplest way is to try every order of the `n` people and count the ones that keep all the relations. But 10 people already have over 3 million orders. We need a way to see that a place has no choice, without trying the choices.

Look at the front of the line. The person there can't have anyone taller. The same holds for each later place: whoever stands next can't still be waiting for someone taller.

So call a person **free** when everyone known to be taller is already in the line. **Only a free person can come next.** If exactly one person is free, that place is forced.

To know who is free, keep a count for each person: how many taller people are not in the line yet. A count of zero means free. Placing a person lowers the count of everyone that person is taller than.

The picture below fills the line for the fourth example. Watch the counts: each step before the last brings exactly one of them to zero, and that person is next.

<figure data-figure="take"></figure>

This is a topological sort, an order in which every arrow points forward. Building it from counts is known as Kahn's algorithm. The extra rule here is that there may never be two free people at once.

### Two free people

Checking only the start is not enough. In the next picture one person must stand first, but that frees two people together.

<figure data-figure="fork"></figure>

Neither waits for the other, not even through a chain of other people. If the rest can be lined up at all, either of them can go first, so there are at least two orders. If the rest can't be lined up, there are none. Both ways, the answer is false, and we can stop at once.

A version that only asks "did everyone get placed?" returns true here, which is wrong.

### Nobody free

The relations can also contradict each other. In the third example, 0 is taller than 1, 1 is taller than 2, and 2 is taller than 0.

<figure data-figure="circle"></figure>

A loop can also sit further down the line. The people above it are placed, and then nobody is free. So the last check is `placed == n`: if anyone is left over, no order fits.

### Why it is correct

If the walk returns true, every place had exactly one person who could take it. Any order that fits must make the same choices, so there is only one. If it returns false, there was either a second choice or a loop.

A repeated relation does no harm. It adds two to the count and is stored twice, so placing the taller person takes both away.

### Cost

Let `m` be the number of relations. Each person is placed at most once, and each relation is read once to raise a count and at most once to lower it. That is O(n + m) time. The stored relations and the counts take O(n + m) space.
