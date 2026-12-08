## Split, then check each token once

Split the sentence on spaces. Empty pieces, which come from repeated or leading spaces, are dropped by the split itself. Each remaining token is checked on its own.

To check a token, walk its characters once and keep two counts: hyphens and punctuation marks. Reject the token as soon as a rule breaks:

- A digit rejects it.
- A second hyphen rejects it. A hyphen at the start or the end rejects it, and so does a hyphen with a non-letter on either side.
- A second mark rejects it. A mark that is not the last character rejects it.

If the token gets to the end of the walk, it is valid.

Take `we ran fast. twice!`. The tokens are `we`, `ran`, `fast.` and `twice!`. Each has no digit and no hyphen, and its one mark is at the end, so all four are valid. The answer is 4.

Each character is looked at once, so the time is O(n) for a sentence of length n. The split makes a new list of tokens, so the space is O(n) as well.
