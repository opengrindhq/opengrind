## Check each token in one scan

Each rule is easy alone. The hard part is that they mix two questions: how many of a character there are, and where it sits.

The simplest way takes the rules one at a time. Read the token once to look for digits, again for its hyphens, and again for its marks. That is up to three readings of every character. It is correct, and the time still grows in step with the sentence.

One reading is enough, because **a rule always breaks at one character, and we can tell when we reach it**:

- A digit breaks the first rule wherever it is.
- A hyphen breaks its rule if it is the second one, or if either neighbour is not a letter. At the start or end of the token one neighbour is missing, so the rule breaks there too.
- A mark breaks its rule if anything comes after it.

So cut the sentence into tokens at the spaces, and drop the empty pieces that wide gaps leave. Then scan each token from left to right. At the first broken rule, reject the token and stop. If the scan reaches the end, count it.

The picture below scans the four tokens of the second example. Watch where each scan stops.

<figure data-figure="scan"></figure>

The third example has a hyphen in the right place, and two tokens that are only a mark. The picture below scans it one token at a time.

<figure data-figure="hyphens-and-marks"></figure>

### Why it is correct

A broken rule stays broken, whatever comes later in the token. So stopping early never rejects a valid word. A token whose scan reaches the end had every character checked against every rule, so nothing was missed.

The check for a second mark never decides anything. In `a!!`, the first mark already fails, because another character comes after it. So a second mark is never reached. The code still counts marks, to match the rule as it is written.

### Traps

- **Forgetting where the mark sits.** Counting marks is not enough: `b.c` has only one, but in the middle. The picture below shows it. The test `mark-in-middle` checks this.

<figure data-figure="mark-anywhere"></figure>

- **Forgetting the hyphen's neighbours.** `ab-` has one hyphen with nothing after it, as in `hyphen-at-end`. In `a-!` there is a neighbour, but it is a mark. That is the test `hyphen-then-mark`.
- **Allowing a second hyphen.** Both hyphens of `a-b-c` have letters on both sides. Only the count rejects it, in `two-hyphens`.
- **Asking for a letter.** No rule does, so `!` alone is a valid word. The test `lone-mark` checks this.

### Cost

For a sentence of `n` characters, each one is read once to find the tokens and at most once in a scan. So the time is O(n). Three readings per token would also be O(n): one scan saves repeated work, not a whole order of growth. The list of tokens takes O(n) space.
