## Pattern

Put everything in a hash set, then let each item remove the ones it makes unnecessary.

## Key insight

Reading runs to the next marker, so a longer word shows its own endings for free. Only a word that ends no other word needs letters and a marker of its own.

## Questions that lead there

1. Show `question`. If every word got its own letters and its own `#`, what would each one cost?
2. Show `reading` with only the string. Start at position 2. Which word do you read, and what stops you?
3. Show the ending. What did "an" add to the length of the string?
4. Can you read "spa" out of `span#`? Try it, then show the beginning.
5. So when does a word need its own letters?
6. How would you check that with no cleverness at all? Show `every-pair`, then step through it.
7. How many checks is that for 2,000 different words?
8. Now start from the longer word. Which words does "span" make free, and how many can there be when a word has at most 7 letters?
9. What could you keep the words in, so that dropping one is quick? Show `walk`, then step through it.
10. "an" came before "span" in the list. Why did that cause no trouble?

## Traps

- **Counting every word.** Ask what happens when the same word appears four times. Let them run `all-same`.
- **Comparing repeats with each other.** In the pair check, two equal words each end with the other, so both vanish. Let them run `all-same`: it gives 0.
- **Checking only the words before it.** Ask whether the order of the list can change the string. Let them run `order-trap`.
- **Checking the beginning instead of the ending.** Ask whether "cat" can be read out of `cats#`. Let them run `prefix-not-suffix`.
- **Letting a word remove itself.** The endings must start at the second letter, not the first. Let them run `single-letter`: it gives 0.

## Prerequisites

- Hash sets: adding a word, and removing one that may not be there.
- Slicing a string from a position to its end.
