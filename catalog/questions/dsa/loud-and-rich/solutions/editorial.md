## Search upward from every person

The quietest person above you may be many links away. `richer` lists only single links, so we have to follow them.

The simplest way is one search for each person. Start at person `x` and go up to everyone directly richer. Then go up from each of those, until nobody new turns up. That is the group of `x`. Keep the member with the lowest level.

The picture below does this on the last example. Watch how often the same people turn up.

<figure data-figure="search-up"></figure>

It is correct, because every person in each group is looked at. Marking the people already found keeps the search from repeating anyone reached by two routes.

But each person starts again from nothing. One search can read all `m` pairs, and there are `n` searches. That is O(n × (n + m)) time. With 500 people and every pair listed, it reads about 20.8 million links, though only 124,750 pairs exist. The lists and the marks take O(n + m) space.

## Sweep from the richest down

Look at the full grid again. Row 0 is row 1 and row 4 put together, plus person 0. Persons 1 and 4 are the two people directly above person 0.

So person 0 needs no search. The quietest of the group is one of three people: person 0, the answer of person 1, or the answer of person 4. **Your answer is the quietest among yourself and the answers of the people directly above you.**

That works only if those answers are finished first. So count, for each person, the people directly above who are not yet taken. A person with a count of zero is ready and joins a line.

Take the next person from the line. Pass their answer to each person directly below, who keeps the quieter of the two names. Then lower that person's count by one. If it reaches zero, they join the line.

The picture below runs this on the same example. Watch person 0: the first name they get is not the last.

<figure data-figure="hand-down"></figure>

Taking people so that each comes after everyone above them is called a topological sort. Doing it with counts and a line, or queue, is Kahn's algorithm.

### Why it works

A person joins the line only when everyone directly above has been taken. By then each of them has passed down a final answer. Together with the person's own name, those answers cover the whole group.

Someone reached by two routes, like person 5 above person 0, is no problem. Hearing about them twice doesn't change who is quietest. No chain of pairs leads back to its start, so everyone gets taken.

### The traps

It is tempting to compare levels with only the people directly above. The picture below runs that rule on `two-steps-up`.

<figure data-figure="one-arrow-up"></figure>

It returns 2, 1, 2, but the answer is 2, 2, 2. Pass down the *answer* of the richer person, not the richer person.

Following the pairs in the order given fails too. On `poorest-pair-first`, person 0 is told about person 1 before person 1 has heard from anyone. One pass over that list returns 1 for person 0, and the right answer is 3.

### Cost

Each person is taken once. Each pair is read once to build the lists, and once to pass a name down. That is O(n + m) time. The lists, the counts, the answers and the line take O(n + m) space.
