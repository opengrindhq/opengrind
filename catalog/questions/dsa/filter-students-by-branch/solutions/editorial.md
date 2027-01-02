## Delete what does not match

Each record is easy to judge: cut it at its two commas and look at the branch. What takes care is how we drop the others, and how strict "exactly Foundry" is.

A first idea is to delete. Copy the list, then go down it. When the branch is exactly `Foundry`, rewrite the record in its output form and step on. Otherwise, take the record out.

A list has no holes, so every line below the deleted one must move up one place. The picture below runs this on the third example. Watch the blue lines: each of them had to move.

<figure data-figure="delete-lines"></figure>

Notice that a delete does not step down. The next record has just moved into the same row. Stepping on anyway would skip it. On the test `case-trap`, that mistake returns `FOUNDRY` as a match, because nobody looked at it.

The result is right, and the order is kept. But six records already cost 5 + 3 + 2 = 10 moves. With 100,000 records and no match, it is about 5 billion. That is O(n²) time. The copy takes O(n) space.

A built-in "remove at this position" does not help. It hides the same moves inside one call.

## One pass with an exact match

Nothing forces us to repair the old list. Whether a record is kept depends on that record alone. So leave the list as it is, and add each match to the end of a new one.

The picture below walks the same example. Watch the branch column: only an exact match adds a line to the answer.

<figure data-figure="walk"></figure>

Two records come close. `foundry` has a small f, and `Foundry Shop` has more text after the match. Comparing the whole branch with `==` (or `equals` in Java) turns both away.

One case is left: the answer may still be empty at the end. The second example shows it.

<figure data-figure="none-kept"></figure>

The check for an empty answer comes after the loop. Before that, a later record could still match. An empty `records` list needs no extra code: the loop does nothing, and the message is returned.

### Why it is correct

Every record is read, and each is compared with the exact rule. So no match is missed, and nothing else gets in. Lines join the end of the answer in reading order, which is the order the task asks for.

The usual mistake is to be too kind to the branch:

- Searching the line for the text `Foundry` accepts `Foundry Shop`. The test `near-name-trap` catches it.
- Lowercasing the branch accepts `foundry`. The test `case-trap` catches it.
- Trimming spaces accepts `Foundry` with a space after it. The test `trailing-space` catches it.

### Cost

Each record is cut and compared once. A record is short, so that is constant work, and the whole walk is O(n) time. The answer can hold a line for every record, so it takes O(n) space.
