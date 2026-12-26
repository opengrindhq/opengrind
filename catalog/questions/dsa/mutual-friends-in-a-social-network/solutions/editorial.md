## Nested scan

A mutual friend is on two lists at once: the friends of `a` and the friends of `b`. When we see a person on one list, we can't tell whether the other list has it too.

The simplest way is to go and look. Take each friend of `a` and scan the friends of `b` for that person. Stop at a match, and add the person to the answer. At the end, sort the answer.

The picture below steps through the first example, where `a` is 0 and `b` is 1. The grid has a row for each friend of 0 and a column for each friend of 1.

<figure data-figure="scan"></figure>

This is correct, because every friend of `a` is either found or compared with the whole list of `b`. But look at the rows with no match. Each took a full scan to learn one thing: this person isn't there.

Say `a` has `d_a` friends and `b` has `d_b`. In the worst case every friend of `a` is compared with every friend of `b`. That is O(d_a × d_b) time. With 50,000 friends each, it comes to 2.5 billion comparisons. The `k` people in the answer take O(k) space.

## One lookup for each friend

Every scan asks the same kind of question: is this person a friend of `b`? The list of `b` never changes, so we can prepare it once.

Put the friends of `b` in a set. A set finds a person directly, in about one step, however many it holds. So each friend of `a` now costs one lookup, not a scan:

1. Ask the set about each friend of `a`.
2. Keep the ones it holds.
3. Sort the people kept.

The picture below asks about the same three friends. An orange line joins 1 to everyone in the set. Watch for the friend that both a blue and an orange line reach.

<figure data-figure="lookup"></figure>

A set that finds things directly like this is called a hash set.

### Why it's correct

The set holds exactly the friends of `b`. So a friend of `a` that is in the set is a friend of both, and one that isn't can't be shared. Every friend of `a` gets asked about, so nobody is missed. No friend is listed twice, so nobody is added twice.

`a` and `b` never appear in the answer, even when they are friends. Nobody is on their own list. Adding each person to their own list is a tempting shortcut, and it breaks this. When 0 and 1 are friends and share nobody, it returns `[0, 1]`, not `[]`.

### The order of the lists

The friend lists come in no particular order. That causes two slips.

The first is forgetting the sort. If the friends of `a` are `[3, 1, 2]` and the friends of `b` are `[2, 0, 3]`, the people kept are `[3, 2]`. The answer is `[2, 3]`.

The second is walking both lists side by side, always dropping the smaller friend. On sorted lists that works. The picture below runs it on lists that aren't sorted, and it drops the one shared friend.

<figure data-figure="sorted-walk"></figure>

### Cost

Building the set takes one step per friend of `b`. The pass takes one lookup per friend of `a`, and a lookup is constant time on average. Sorting the `k` people kept takes O(k log k). Together that is O(d_a + d_b + k log k) time.

The set and the answer take O(d_b + k) space. That extra memory is what the speed costs.
