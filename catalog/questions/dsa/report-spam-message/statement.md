You get a message as a list of words, `message`, and a list of banned words, `banned_words`.

A word in the message is a hit when it matches a banned word exactly, letter for letter. Every word in the message counts on its own, so a banned word that appears twice in the message gives two hits. `banned_words` may list a word twice, but each word in the message is still one hit at most.

<figure data-figure="question"></figure>

A message is spam when it has at least two hits. Return `true` if `message` is spam, and `false` otherwise.

## Constraints

- `1 <= message.length, banned_words.length <= 10^5`
- `1 <= message[i].length, banned_words[i].length <= 15`
- Every word uses only lowercase English letters.
