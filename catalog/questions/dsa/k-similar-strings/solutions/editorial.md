## Search every swap

When a letter repeats, several copies could fill the same position. Some choices cost more swaps than others, and you can't tell which by looking.

The simple way is to try everything. Think of each string as a point. A line joins two points when one swap turns one string into the other. Now we want the shortest path from `s1` to `s2`.

Every swap costs one step. So look at all strings one swap away, then all strings two swaps away, and so on. The first time the target appears, no shorter way exists. This is breadth-first search. It keeps the waiting strings in a queue: they join at the back and leave from the front.

The picture below runs it on the fourth example. Watch how fast the lower part fills.

<figure data-figure="every-swap"></figure>

The five letters `abbcb` have only 20 different orders, and the search reached 19 of them. With 20 letters there can be trillions.

### Cost

Let S be the number of strings reached. Each one has about n² / 2 pairs of positions, and building a new string copies n letters. That is O(n³ × S) time. Storing the strings takes O(n × S) space.

## Fix the leftmost wrong letter first

Most of those swaps lead nowhere. We need a rule that keeps only the useful ones.

Look at the leftmost position that is wrong. The letter it needs must come from somewhere to its right. A quick idea is to take the first matching letter. The picture below shows that walk on the same example.

<figure data-figure="first-match"></figure>

It makes four swaps instead of two. The first swap took a `b` that was already right. So rule out right positions. Two copies of `b` are still left, at positions 2 and 4, and the nearer one costs an extra swap. We can't tell which copy is best, so we try each one.

That gives the search far fewer swaps to try. At each string, find the leftmost wrong position. Swap in the letter it needs from every later position that holds that letter and is itself wrong. The picture below looks at one later position in each step.

<figure data-figure="leftmost"></figure>

The answer is the same, and only 5 strings were reached instead of 19.

### Why nothing is missed

Call the leftmost wrong position `i`. Take any best plan and follow its letters. Position `i` gets its letter from some position `j`. Position `j` gets its own from another position, and so on, until the trail comes back to `i`. That is a loop.

A loop of L positions takes L − 1 swaps. Each swap can put one letter right and leave a loop one shorter. We may begin at any position of the loop, so we may begin with the leftmost wrong one.

A right position never needs to be in a loop. It gives away the same letter it takes in, so that letter could skip it, which saves a swap. So the first swap of some best plan is always among the ones we try.

This also shows why halving the count of wrong positions fails. In `trap-halve`, three wrong letters form one loop, so they take 2 swaps, not 1.

### Remember the strings already reached

Different swaps can lead to the same string. In the second example, both first swaps of `aabb` lead on to `bbaa`. A set of strings already reached lets each one be searched once. On `max-rotation` the search reaches 13,120 strings. Without the set, it would list more than 1.2 million, nearly all repeats.

### Cost

Each string tries at most n swaps, and building a new string copies n letters. That is O(n² × S) time, and O(n × S) space for the strings. S is much smaller than before, but it can still grow quickly with the length. The limit of 20 letters keeps it small enough.
