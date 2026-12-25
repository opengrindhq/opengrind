You are given two strings, `key` and `message`. The message is written in a secret code, and the key tells you how to read it.

Read `key` from left to right. Each letter stands for a plain letter, decided the first time it appears:

- The first new letter stands for `a`, the next new letter for `b`, and so on up to `z`.
- A letter that appears again later in the key changes nothing.
- Spaces in the key are skipped. They never stand for a letter.

<figure data-figure="question"></figure>

Decode `message`: replace each letter with the plain letter it stands for. Every space stays a space, in the same position.

Return the decoded message.

## Constraints

- `26 <= key.length <= 2000`
- `key` has lowercase English letters and spaces, and every letter from `a` to `z` appears in it at least once.
- `1 <= message.length <= 2000`
- `message` has lowercase English letters and spaces.
