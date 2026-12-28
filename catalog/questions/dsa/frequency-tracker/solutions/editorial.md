## Scan every count on each query

A question names a number of copies, not a value. So we don't know which value to look at, and every add or delete can change the answer.

The simplest way is to keep how many copies each number has. An `add` raises one count, and a `delete_one` lowers one if it can. For `has_frequency`, read the counts one by one until one matches.

The picture below runs the fourth example. Watch the brace: it marks the counts each question reads.

<figure data-figure="scan"></figure>

It is correct, because it looks at every number that could match. An `add` or `delete_one` takes O(1) time. A `has_frequency` takes O(n), where `n` is how many different numbers were ever added. With 50,000 numbers and 50,000 questions, that can be 2.5 billion reads. Space is O(n).

## Count of counts, updated on each change

A question never asks which number matches. It only asks whether there is one. So keep that fact ready: for each number of copies, how many numbers have exactly that many.

This second table is cheap to keep right. **One call changes one number, by one copy.** So that number leaves one entry and joins the entry next to it. Every other number stays where it was, so no other entry can change.

The picture below shows this on the same example. Each number stands in the column for its copies, and the bottom row is the second table. Watch the bottom row: orange lost a number, blue gained one, and a question reads a single entry.

<figure data-figure="levels"></figure>

In code, both tables are hash maps, which find an entry by its key in O(1) time on average. `count` goes from a number to its copies. `numbers_with` goes from copies to how many numbers have that many. This is often called a frequency of frequencies.

### Why it's correct

Each change lowers the entry the number left and raises the one it joined. So every entry always equals how many numbers have that many copies. The answer is true exactly when the entry asked for is above zero.

Two cases have only one side. A new number leaves no entry, because it had no copies. A number that loses its last copy joins none.

Lowering the old entry is the step people forget. The picture below leaves it out, on the test `trap-old-count-stays`.

<figure data-figure="old-count-stays"></figure>

Check that the entry is above zero, not only that it exists. An entry stays in the map after its last number leaves, and then it holds 0. In the test `drops-back-down`, 6 goes up to two copies and back to one. The entry for 2 is still there, but the answer for 2 is false.

A `delete_one` for a missing number must stop before it changes anything. Otherwise its count drops below zero, and the next `add` brings it only back to zero. The test `delete-missing-then-add` catches this.

### Cost

Every call touches at most three map entries, so each takes O(1) time on average.

Space is O(n) for `n` different numbers. The second table is never larger than the most copies any number has reached, and each new entry in it needs an `add`. So both tables together hold at most two entries for each `add`.
