## Check each word against the others

A word can sit anywhere inside another one, and that other word can be anywhere in the list. So neither place can be guessed.

Call a different word that holds ours a host. A word is in the answer exactly when it has a host. That depends on nothing else, so we can take the words one at a time.

For each word, try every other word in the list. Make one test: does it hold our word, with all the letters side by side and in order? Most languages have that test built in, such as `word in other` in Python. If the answer is yes, keep the word and stop looking.

The picture below runs this on the first example. Watch how each row ends. It ends at a green host, or with every word crossed out.

<figure data-figure="every-pair"></figure>

### Why nothing is missed

If a word has a host, that host is somewhere in its row. We try the whole row, so we reach it, unless an earlier host stopped us first. Either way the word is kept. And we keep a word only after seeing a host, so nothing is kept wrongly.

Two slips break this:

- **Trying a word on itself.** Every word holds itself, so every word would be kept. `example-3` should give an empty list, and it would give both words.
- **Going on after the first host.** `og` sits in `dog` and in `catalog`. Without the stop, it is listed twice.

### Looking only at the front

It is tempting to ask whether another word starts with ours. That is a different test. The picture below runs it on the words `star`, `tar`, `art` and `start`.

<figure data-figure="front-only"></figure>

It tries one place in each other word, the front. So it misses `tar` and `art`, which sit further along.

### Looking only at later words

Some pair loops start the inner loop just after the outer one, to visit each pair once. The picture below does that with `abcd`, `abc` and `ab`.

<figure data-figure="later-only"></figure>

That works when a pair reads the same both ways. Here it doesn't: `abcd` holds `abc`, but `abc` doesn't hold `abcd`. So each pair has to be tested in both directions.

### Cost

Call the number of words n and the longest word's length L. There are n · (n − 1) tests to make. One test may try up to L places in the host, and compare up to L letters at each. That is O(n² · L²) time.

At the limits there are 9,900 tests of at most 240 letter comparisons each. That is under 2.4 million, so this simple method is fast enough.

A host must be longer than the word it holds, so you could skip every other word that isn't longer. That saves tests, but the bound stays the same.

The list of kept words takes O(n) space. Nothing else grows with the input.
