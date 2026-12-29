## Pattern

Fix one half of a pair, work out what the other half must be, and look up how often it appears.

## Key insight

Once a word is chosen as the first half, the second half can only be what is left of the target. So each word needs one lookup in a table of counts, not a scan of the list.

## Questions that lead there

1. Show `question`. Which pairs of words spell the target, and does their order matter?
2. How would you count the pairs with no cleverness at all? Show `every-pair`, then step through it.
3. Why do the cells with a dot stay out, even when the text would fit?
4. How many joins is that for a hundred words?
5. Take one word as the first half. What must come second? Show `forced-half`, then step through it.
6. What if the word doesn't start the target?
7. You know the text you need. How could you learn how many positions hold it, without scanning the list again?
8. Show `row-lookup`, then step through it. How much of the grid does one lookup settle?
9. When what is left equals the word itself, what does the table's count include that it shouldn't?

## Traps

- **Pairing a word with itself.** Ask: "How many 3s are in this list, and how many does the pair need?" Let them run `trap-self`.
- **Skipping a word whenever the rest equals it.** Only its own position must go; other copies are real partners. Let them run `twin-words`.
- **Remembering which texts appear, but not how often.** Ask how many positions could come second. Let them run `repeated-texts`.
- **Looking only at later positions for the second half.** The first half may sit after the second. Let them run `example-3`.

## Prerequisites

- Checking whether one string starts with another, and cutting off that part.
- A hash map from a text to a count.
