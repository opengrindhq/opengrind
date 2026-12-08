## Pattern

Counting matches against a list you can look up in one step. Build the lookup once, then count as you read.

## Key insight

Each word in the message can be checked on its own, so the only real question is how to answer "is this word banned?" quickly. Once a word is found in the banned list, it is one hit, and the message is spam at the second one. Every copy of a word is a separate hit.

## Questions that lead there

1. How many hits does a message need to be spam?
2. If one word appears twice in the message and it is banned, how many hits is that?
3. How long does it take to search the banned list for one word? How many words are there to search for?
4. Is there a structure that answers "is this word in my list?" in one step?
5. Build it from the banned words. Now how many steps does the whole message take?
6. When can you stop reading the message?

## Traps

- **Counting distinct words.** Ask: "If the same banned word shows up twice, how many hits is that?" Let them run `repeat-same-word`.
- **Stopping at one hit.** Ask: "Does a single banned word make a message spam?" Let them run `single-word`.
- **Counting by banned entry.** Ask: "If the banned list names a word twice, is a single message word two hits?" Let them run `repeat-in-banned`.
- **Matching prefixes.** Ask whether a longer word that starts with a banned word is the same word. Let them run `prefix-trap`.

## Prerequisites

- Lists and loops over them.
- What a hash set is, and that a lookup in it takes about the same time whatever its size.
