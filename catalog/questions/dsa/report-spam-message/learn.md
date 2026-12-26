## Pattern

Put the list you keep asking about into a set once, then count hits as you read.

## Key insight

Every word of the message asks "is this word banned?", and the banned list never changes. Put it in a set first, and each word needs one lookup instead of a scan. Each yes is one hit, repeats included, and the second hit settles the answer.

## Questions that lead there

1. Show `question`. How many hits does a message need to be spam, and which words here are hits?
2. How would you decide whether one word is banned, with no cleverness at all?
3. Show `scan-each`, then step through it. When can a word's scan stop early, and when must it take the whole row?
4. With 100,000 words in each list and no hits, how many comparisons is that?
5. The banned list is the same for every word. What could you prepare once, before reading the message?
6. Show `ask-the-set`, then step through it. When the set says no, which comparisons does that one answer settle?
7. Why is it safe to stop at the second hit?
8. Show `one-hit`, then step through it. What do you know when the message ends first?
9. If one banned word appears twice in the message, how many hits is that? Show `lost-copy` to see a count that gets it wrong.

## Traps

- **Counting different words.** Ask: "If the same banned word shows up twice, how many hits is that?" Let them run `repeat-same-word`.
- **Stopping at one hit.** Ask: "Does a single banned word make a message spam?" Let them run `single-word`.
- **Counting by banned entry.** Ask: "If the banned list names a word twice, is a single message word two hits?" Let them run `repeat-in-banned`.
- **Matching prefixes.** Ask: "Is a longer word that starts with a banned word the same word?" Let them run `prefix-trap`.

## Prerequisites

- Lists and loops over them.
- Sets: adding a word, and asking whether a word is in one.
