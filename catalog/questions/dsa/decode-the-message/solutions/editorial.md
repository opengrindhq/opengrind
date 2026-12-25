## Give out plain letters in order of first appearance

The message is easy to read once we know what each letter stands for. The key holds that, but only as an order: a letter's meaning depends on how many new letters came before it.

**Brute force.** For each letter of the message, read the key from the front and count the new letters until we reach it. The fifth new letter stands for `e`. This is correct, but every message letter reads the key again. With 2,000 characters in each string, that is up to 4 million reads.

**The insight.** The key never changes, so a letter stands for the same plain letter every time. We can read the key once and write down all 26 answers.

We keep them in a table that goes from key letter to plain letter. In code it is a hash map, or an array with a slot for each character. The picture below fills it from the second example's key. Watch the grey spaces: they take no box.

<figure data-figure="fill-table"></figure>

Now each message letter needs one look at the table.

<figure data-figure="decode"></figure>

### Letters that come back

A key letter may appear again. By then it has its plain letter, so the code checks the table first and skips a letter that is already there. The next picture shows a key that ends with three repeats.

<figure data-figure="repeat"></figure>

### Why it is correct

Each new letter takes the next plain letter, so the `n`th new letter gets the `n`th letter of the alphabet. That is the rule in the question. Repeats and spaces take nothing, so they never shift the count. Every letter from `a` to `z` is in the key, so every message letter is in the table. A space is not, and it is copied as it is.

### Two ways to get it wrong

**The table turned round.** If the table goes from plain letter to key letter, it encodes the message. The first example can't show this, because its key is the alphabet backwards, and that table is the same both ways. The test `direction-trap` does show it.

<figure data-figure="wrong-way"></figure>

**Counting from the last appearance.** If each letter counts from its last appearance, the order changes. The repeated letters move to the back, and the letters after them move up. The test `last-seen-trap` catches it.

<figure data-figure="last-place"></figure>

### The cost

We read the key once and the message once, so the time is O(K + M), for a key of length K and a message of length M. The table never holds more than 26 pairs, so the extra space is O(1), besides the answer.
