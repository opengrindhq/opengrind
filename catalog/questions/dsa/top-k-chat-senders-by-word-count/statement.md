You are given the messages of a chat, in the order they were sent. Message `i` was sent by `senders[i]` and says `texts[i]`. A sender can appear many times.

A word is a run of characters with no space in it. Only the space character separates words. A text can start or end with spaces, or have several in a row, and these add no words. A text with no words adds 0.

A sender's total is the number of words in all their messages together. Return the names of the `k` senders with the highest totals, highest first. If two senders have the same total, the name that comes first in code point order goes first. For lowercase names, that is alphabetical order.

A sender whose total is 0 still counts as a sender.

<figure data-figure="question"></figure>

## Constraints

- `1 <= k <= number of distinct senders`
- `1 <= senders.length == texts.length <= 100000`
- Each sender name has 1 to 10 characters, all at or below U+FFFF.
- Each text has at most 100 characters and may be empty.
