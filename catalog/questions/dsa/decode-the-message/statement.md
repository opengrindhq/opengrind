You are given two strings, `key` and `message`. The key is a cipher key and the message is a secret written with it.

Build a table from the key. Read `key` from left to right. Each lowercase letter gets a plain letter the first time it appears: the first new letter gets `a`, the next new letter gets `b`, and so on. A letter that shows up again later in the key is ignored. Spaces are skipped and never get a letter.

Decode `message` with this table. Each letter in the message is replaced by the plain letter it was given. Every space stays a space.

Return the decoded message.

## Constraints

- `26 <= key.length <= 2000`
- `key` has lowercase English letters and spaces, and every letter from `a` to `z` appears in it at least once.
- `1 <= message.length <= 2000`
- `message` has lowercase English letters and spaces.
