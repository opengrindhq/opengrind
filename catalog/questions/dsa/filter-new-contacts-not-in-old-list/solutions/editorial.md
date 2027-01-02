## Compare with every old contact

A new contact can clash with any old one, by name or by phone. We don't know which old contact to look at, or whether there is one at all.

The simplest way is to look at all of them. Take one new contact and compare it with each old contact in turn. If the names are equal, or the phones are equal, drop it and stop looking. If the old list runs out with no match, keep its position.

The picture below walks the first example. The grid has a row for each new contact and a column for each old one. Each step compares one pair. Watch how long the rows of the kept contacts take.

<figure data-figure="every-pair"></figure>

It is correct, because a contact is kept only after every old contact has been checked. But a kept contact needs the whole old list read again. With 100,000 contacts in each list, that is up to 10 billion comparisons.

For `n` new contacts and `m` old ones, this is O(n × m) time. The kept positions take O(n) space.

## Build two lookup sets

Look at what each comparison asks. Is this name the old contact's name? Is this phone the old contact's phone? We ask that of every old contact, but we only want one answer: does the name or the phone appear anywhere in the old list?

So read the old list once and remember what it holds. Put every old name in one set, and every old phone in another. A set holds each value once, and can say almost at once whether a value is in it.

Then take each new contact and ask two questions:

1. Is its name in the set of names?
2. Is its phone in the set of phones?

If either answer is yes, drop it. If both are no, keep its position.

The picture below runs this on the same example. The first steps read the old list and fill the sets. Then watch the grid: two lookups settle a whole row, where the first approach needed up to three comparisons.

<figure data-figure="two-lookups"></figure>

A set that finds a value this way is called a hash set.

### Why nothing is missed

The sets hold every old name and every old phone. So a name that isn't in the first set differs from every old name, and the same goes for phones. Two answers of no rule out every old contact. One yes means that some old contact matches, and it doesn't matter which.

Both questions are needed. In the test `phone-only-trap`, the old contact is `ana` with phone `555`, and the new one is `bo` with phone `555`. Checking only names keeps position 0, but the answer is empty.

The two sets must also stay apart. In `cross-field-trap`, a new contact is named `555`, which is an old contact's phone number. That is not a match. With one shared set, both new contacts there are dropped by mistake, and the answer is to keep both.

### Cost

Reading the old list adds `m` names and `m` phones. Each new contact then takes two lookups. Adding to a set and looking in it take constant time on average, so this is O(n + m) time. The sets hold up to `2m` values and the answer up to `n` positions, so it is O(n + m) space.
