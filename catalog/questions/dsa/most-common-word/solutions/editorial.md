## Count runs of letters in one pass

Counting words is easy once you have them. The hard part is that one word can be written many ways: `Red?`, `red!` and `RED.` must all count as `red`.

The first idea most people try is to lowercase the paragraph and cut it at the spaces. The picture below does that on the second example. Watch what each piece still carries when it reaches the table.

<figure data-figure="cut-at-spaces"></figure>

The capitals are gone, but the marks are not. The three pieces with `red` in them never meet, so the count is wrong.

### Let the letters decide

The statement says what a word is: a run of letters. So don't look for spaces. Read one character at a time and ask only whether it is a letter.

- **A letter** joins the word being built.
- **Anything else** closes that word, if there is one. Two marks in a row close nothing the second time, because no letters came between them.

A closed word that is banned is skipped. Any other word adds 1 to its count in a hash map, a table that finds a word's count in one lookup.

The picture below runs this on the fourth example, one closed word at a time. The first step makes the lowercased text. Then watch `dog!`, `dog's` and `DOG` all add to one entry.

<figure data-figure="count-words"></figure>

Every letter belongs to exactly one run, so every word is closed once, and then skipped or counted once.

Three details are easy to miss:

- **Lowercase before the banned check.** The banned words are in lower case. If `HIT` is checked as written, it slips through. The test `banned-upper` catches this.
- **Close the last word.** The paragraph may end on a letter, with nothing after it to close the word. Adding one space at the end fixes that. In the test `single-word`, the only word is lost without it.
- **Don't delete the marks first.** Then `it's` becomes `its`, but it should be `it` and `s`. The test `apostrophe-split` catches this.

### Pick the largest

Now go through the table once and remember the word with the largest count so far.

<figure data-figure="largest"></figure>

The statement promises a single winner, so there is no tie to break, and the order of the entries doesn't matter.

### Cost

Let `n` be the length of the paragraph and `b` the number of banned words. Each character is read once. Looking up a word costs its length, and all the words together are no longer than the paragraph. Building the banned set takes `b` steps, since a banned word has at most 10 letters. The time is O(n + b).

The lowercased text and the table hold at most about `n` characters each, and the set holds the banned words. The space is O(n + b).
