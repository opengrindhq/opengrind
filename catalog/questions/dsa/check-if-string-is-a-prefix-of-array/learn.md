## Pattern

Matching pieces in order: walk along one string and check each piece where the last one stopped.

## Key insight

The words are joined in order with no gap, so each word can start at only one position: where the word before it stopped. Keep that position, `pos`. A word that doesn't agree there means no. Reaching the end of the target just as a word ends means yes.

## Questions that lead there

1. Show `question`. How many of the words do you need here? Did you know that before you started?
2. Suppose you join one word and compare, then two words, then three. Which letters do you read again each time?
3. The first word agrees. At which position must the second word start? Could it start anywhere else?
4. So what is the one number to remember between words? Show `walk`, then step through it. Before each step, ask where `pos` goes next.
5. When can you say yes? Do the words that are left over matter?
6. The target is `ab` and the words are `a` and `bc`. Is the answer yes? Show `cut-word`, then step through it.
7. The first word agrees. Is that enough to say yes? Show `second-word`, then step through it.
8. One word doesn't agree. Could using more words still help?
9. Every word agreed, but the list ran out before the target did. What do you return?

## Traps

- **Checking only the first word.** Ask what the second word has to do. Let them run `first-word-only`.
- **Letting the target end inside a word.** Joining everything and asking whether it starts with the target does this. Let them run `one-word-part`.
- **Insisting on every word.** Ask whether leftover words matter. Let them run `two-words-exact`.
- **Comparing every word with the start of the target.** Only the first word starts at position 0. Let them run `example-1`.
- **Comparing lengths only.** The lengths can add up while the letters differ. Let them run `same-total-length`.

## Prerequisites

- Comparing part of a string with another string, from a given position.
- Keeping a running position while looping over a list.
