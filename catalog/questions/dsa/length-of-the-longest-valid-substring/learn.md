## Pattern

A sliding window over the word, with a set lookup of the few short pieces that end at the newest letter.

## Key insight

When a stretch takes in one letter, only a forbidden string that ends at that letter can be new inside it. The stretch must then start just past that string's first letter, and it never needs to start earlier again.

## Questions that lead there

1. Show `question`. Which stretches of this word are valid, and what makes one invalid?
2. How would you find the longest one with no cleverness at all? Show `every-stretch`, then step through it.
3. Once a stretch holds a forbidden string, what do you know about every longer one from the same start?
4. Which letters does the second walk read that the first walk had already read?
5. Say a stretch is valid and you add one letter. Where can a forbidden string inside it end?
6. So which pieces do you need to look up at each letter, and how many is that? Show `lookups`, then step through it.
7. A piece matches. Where is the earliest place a valid stretch that ends here can start?
8. Can any stretch you ruled out become valid later? Show `slide`, then step through it.
9. What if the string you find starts before the stretch does? Show `no-going-back`, then step through it.

## Traps

- **Starting on the forbidden string's first letter.** The string is still inside. Ask them to read the stretch out loud. Let them run `pair-then-b`.
- **Letting the start move back.** A longer string can end later and start earlier. Ask whether it is still inside the stretch. Let them run `long-string-inside-short`.
- **Looking up pieces of the longest length only.** Shorter strings slip through. Let them run `example-4`.
- **Forgetting to add one to the length.** The first and the last letter of the stretch both count. Let them run `one-letter-kept`.

## Prerequisites

- Cutting a piece out of a string by its first and last position.
- A set, and what one lookup costs.
