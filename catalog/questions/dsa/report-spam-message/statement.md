A chat app runs every message through a spam filter before it is shown. The filter gets the message as a list of words, `message`, and a list of banned words, `banned_words`.

A word in the message is a hit when it matches a banned word exactly, letter for letter. Every word in the message counts on its own, so a banned word that appears twice gives two hits.

A message is spam when it has at least two hits. Return `true` if `message` is spam, and `false` otherwise.

## Constraints

- `1 <= message.length, banned_words.length <= 10^5`
- `1 <= message[i].length, banned_words[i].length <= 15`
- Every word uses only lowercase English letters.
