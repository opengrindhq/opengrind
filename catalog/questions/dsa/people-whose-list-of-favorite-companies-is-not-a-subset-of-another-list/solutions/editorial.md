## Compare sets

Checking whether one list is inside another is easy by eye. The difficulty is doing it for every pair of people, with up to 500 names in a list.

The plain way takes each name in one list and searches the other list for it. One pair can then cost about 250,000 comparisons, because every search may read the whole other list. With 100 people there are thousands of pairs, so the total can pass a billion.

### Look up each name

The search is the slow part. We don't care where a name sits in the other list, only whether it is there. So turn each person's list into a set. A set, also called a hash set, finds a name in about one step, however many names it holds.

The picture below does this for `favorite_companies = [[river, onyx], [onyx, maple, river], [river, cobalt]]`. Watch what ends each check: person 0 needs every name to be found, but person 2 needs only one to be missing.

<figure data-figure="lookups"></figure>

### Check each person against the others

Now check each person against everyone else.

1. Skip the person's own list. Every list holds itself.
2. Skip a list that isn't longer. A shorter one has too few names. One of the same length would have to be the same list, and no two are the same.
3. Look up the person's names in the longer list's set, and stop at the first one missing.
4. If every name is found, leave the person out and stop. If no list passes, keep the person.

The picture below runs this on the same three lists. Watch how few pairs need a lookup. In the grid, only the red and green pairs were opened.

<figure data-figure="pairs"></figure>

### Why it is correct

A person is left out only after one other list held every one of their names, which is exactly the rule. A person is kept only after every other list failed, by length or by a missing name. We go through the people in order, so the answer is already in increasing order.

All the names must be in **one** other list. Take the lists `[ember, maple, river]`, `[ember, maple]`, `[maple, river]` and `[maple, onyx, cobalt, quartz]`. Each of person 0's names appears in someone else's list, but no single list has all three. Person 0 is kept.

### The trap

It is tempting to read the longer list once and wait for the names in order. The next picture tries that on `[ember, maple]` and `[quartz, maple, ember]`.

<figure data-figure="in-order"></figure>

The names are all there, in another order. The shortcut misses that and returns both people.

### Cost

Say there are n people, with at most m names each. Building the sets takes O(n × m) time. There are about n² pairs, and each needs at most m lookups, so the time is O(n² × m). For any two people, only the shorter list is looked up in the longer one. So 100 people make at most 4,950 checks, under 2.5 million lookups in all.

The sets hold every name once more, so the space is O(n × m).
