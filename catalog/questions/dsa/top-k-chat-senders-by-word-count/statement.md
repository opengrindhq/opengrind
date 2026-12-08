Each chat message is one sender and one piece of text. `senders[i]` sent the message `texts[i]`, and messages are listed in the order they were sent.

A word is a run of characters with no space in it. Spaces are the only separator, so a text may have leading, trailing or repeated spaces, and a text with no words adds nothing.

Add up the words each sender has sent across all their messages. Return the names of the `k` senders with the highest totals, highest total first. If two senders have the same total, the name that comes first in code point order goes first.

## Constraints

- `1 <= k <= number of distinct senders`
- `1 <= senders.length == texts.length <= 100000`
- Each sender name has 1 to 10 characters, all at or below U+FFFF, and names are compared by code point order.
- Each text has at most 100 characters and may be empty.
- Only the space character separates words.
